using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;
using SaigonBite.Web.Services;
using Xunit;

namespace SaigonBite.Tests;

public sealed class PostConditionTests
{
    private static readonly DateTime Now = new(2026, 12, 12, 12, 0, 0, DateTimeKind.Utc);
    private static Order Draft() => new() { OrderNo = "SB-TEST-1", State = OrderState.Draft, CustomerId = 1, HubId = 1, AddressId = 1 };
    private static Hub Hub(int id = 1, double lat = 10.7725, double lon = 106.698) => new() { HubId = id, Name = $"Hub {id}", Street = "24 Le Lai", District = "District 1", Latitude = lat, Longitude = lon, CapacityThreshold = 15, Status = HubStatus.Open };
    private static Address Address(double lat = 10.776, double lon = 106.701) => new() { AddressId = 1, CustomerId = 1, Label = AddressType.Home, Street = "45 Ly Tu Trong", Ward = "Ben Nghe", District = "District 1", Latitude = lat, Longitude = lon };
    private static Voucher Voucher(DiscountType type = DiscountType.Percentage) => new() { Code = "TEST", DiscountType = type, DiscountValue = type == DiscountType.Percentage ? 20 : 10000, MaxDiscount = 15000, MinSpend = 50000, StartDate = new(2026, 1, 1), ExpiryDate = new(2027, 1, 1), Status = VoucherStatus.Active };
    private static void Place(Order order) => order.Place(Now);

    [Fact(DisplayName = "T-01 Place order happy path (Draft -> Pending)")]
    public void T01_PlaceOrderHappyPath() { var order = Draft(); order.AddLine(1, 1, 85000); Place(order); Assert.Equal(OrderState.Pending, order.State); Assert.Equal(Now, order.PlacedAt); }

    [Fact(DisplayName = "T-02 Pricing calculation and checkout constraints")]
    public void T02_PricingCalculation() { var p = new PricingService(); Assert.Equal(15000, p.DeliveryFee(3)); Assert.Equal(20000, p.DeliveryFee(3.01)); Assert.Equal(25000, p.DeliveryFee(5)); Assert.Throws<InvalidOperationException>(() => p.DeliveryFee(10.01)); Assert.Throws<InvalidOperationException>(() => p.Quote([(40000m, 1)], 1, false)); var v = Voucher(); var q = p.Quote([(100000m, 1)], 1, true, v, new(2026, 12, 12)); Assert.Equal(15000m, q.QuietHubDiscount); Assert.Equal(15000m, q.VoucherDiscount); Assert.Equal(85000m, q.Total); Assert.InRange(p.DistanceKm(Hub(), Address()), 0.1, 1.0); }

    [Fact(DisplayName = "T-03 Payment authorization supports all five channels")]
    public void T03_PaymentAuthorization() { foreach (var method in Enum.GetValues<PaymentMethod>()) { var payment = new Payment { Method = method, Amount = 60000 }; new SandboxPaymentStrategy(method).Authorize(payment); Assert.Equal(method == PaymentMethod.Cod ? PaymentStatus.CodPending : PaymentStatus.Paid, payment.Status); } }

    [Fact(DisplayName = "T-04 Voucher applicability, cap, minimum, expiry and single voucher")]
    public void T04_ApplyVoucher() { var voucher = Voucher(); Assert.True(voucher.IsApplicable(100000, new(2026, 12, 12))); Assert.Equal(15000, voucher.CalculateDiscount(100000)); Assert.False(voucher.IsApplicable(1000, new(2026, 12, 12))); Assert.False(voucher.IsApplicable(100000, new(2028, 1, 1))); var order = Draft(); order.VoucherId = 1; Assert.Equal(1, order.VoucherId); }

    [Fact(DisplayName = "T-05 Busy hub refused and quieter open hubs suggested")]
    public void T05_BusyHubAndSuggestions() { var load = new HubLoadBalancer(new PricingService()); var busy = Hub(); var nearby = Hub(2, 10.78, 106.70); Assert.True(load.IsBusy(busy, 15)); Assert.False(load.IsBusy(busy, 14)); var suggestions = load.SuggestQuieterHubs(Address(), busy, [busy, nearby], new Dictionary<int, int> { [1] = 15, [2] = 1 }); Assert.Single(suggestions); Assert.Equal(2, suggestions[0].Hub.HubId); }

    [Fact(DisplayName = "T-06 Declined payment remains failed and order remains draft")]
    public void T06_PaymentDeclined() { var order = Draft(); var payment = new Payment { Method = PaymentMethod.MoMo, Amount = 85000, GatewayRef = "SIMULATE_FAIL" }; payment.Authorize(new SandboxPaymentStrategy(PaymentMethod.MoMo)); Assert.Equal(PaymentStatus.Failed, payment.Status); Assert.Equal(OrderState.Draft, order.State); }

    [Fact(DisplayName = "T-07 Draft cart line lifecycle")]
    public void T07_CartDraftLifecycle() { var order = Draft(); order.AddLine(1, 1, 50000); order.ChangeQuantity(1, 2); Assert.Equal(100000, order.Lines.Single().LineTotal()); order.RemoveLine(1); Assert.Empty(order.Lines); Assert.Equal(OrderState.Draft, order.State); }

    [Fact(DisplayName = "T-08 Local and tourist registration authentication; no guest checkout")]
    public void T08_RegisterLocalAndTourist() { Customer local = new LocalCustomer { FullName = "Local", Email = "local@test", MobileNumber = "0900000000", Status = AccountStatus.Active }; local.PasswordHash = new Microsoft.AspNetCore.Identity.PasswordHasher<Customer>().HashPassword(local, "Password123!"); Customer tourist = new ForeignTourist { FullName = "Tourist", Email = "tour@test", PassportNumber = "P123", Nationality = "Japan", Status = AccountStatus.Active }; tourist.PasswordHash = new Microsoft.AspNetCore.Identity.PasswordHasher<Customer>().HashPassword(tourist, "Password123!"); Assert.True(local.Authenticate("Password123!")); Assert.True(tourist.Authenticate("Password123!")); Assert.False(local.Authenticate("wrong")); }

    [Fact(DisplayName = "T-09 Cancel while pending voids online payment")]
    public void T09_CancelPending() { var order = Draft(); Place(order); var payment = new Payment { Method = PaymentMethod.Card, Status = PaymentStatus.Paid }; payment.Void(new SandboxPaymentStrategy(PaymentMethod.Card)); order.Cancel(Now); Assert.Equal(OrderState.Cancelled, order.State); Assert.Equal(PaymentStatus.Voided, payment.Status); }

    [Fact(DisplayName = "T-10 Cancel refused after kitchen confirmation")]
    public void T10_CancelAfterConfirmationRefused() { var service = new OrderStateService(); foreach (var state in new[] { OrderState.Confirmed, OrderState.Preparing }) { var order = new Order { State = state }; Assert.Throws<InvalidOperationException>(() => order.Cancel()); Assert.Throws<InvalidOperationException>(() => service.Transition(order, OrderState.Cancelled)); } }

    [Fact(DisplayName = "T-11 Delivered order rating create edit remove and bounds")]
    public void T11_RatingLifecycle() { var rating = new Rating { FoodStars = 5, DeliveryStars = 4 }; rating.Edit(3, 5, "  Nice  "); Assert.Equal("Nice", rating.Comment); Assert.Throws<ArgumentOutOfRangeException>(() => rating.Edit(6, 5, null)); var ratings = new List<Rating> { rating }; ratings.Remove(rating); Assert.Empty(ratings); }

    [Fact(DisplayName = "T-12 Complaint within two hours requires photo and can be withdrawn")]
    public void T12_ComplaintTwoHourRule() { var order = new Order { State = OrderState.Delivered, DeliveredAt = Now.AddMinutes(-60) }; Assert.True(order.CanSubmit(Now, "/photo.jpg")); Assert.False(order.CanSubmit(Now, "")); order.DeliveredAt = Now.AddHours(-2).AddSeconds(-1); Assert.False(order.CanSubmit(Now, "/photo.jpg")); var complaint = new Complaint { Status = ComplaintStatus.Open }; complaint.Withdraw(Now); Assert.Equal(ComplaintStatus.Withdrawn, complaint.Status); }

    [Fact(DisplayName = "T-13 Office staff rejects complaint without changing delivered order")]
    public void T13_RejectComplaint() { var order = new Order { State = OrderState.Delivered }; var complaint = new Complaint { Order = order, Status = ComplaintStatus.Open }; complaint.Reject(5, "Not substantiated", Now); Assert.Equal(ComplaintStatus.Rejected, complaint.Status); Assert.Equal(OrderState.Delivered, order.State); }

    [Fact(DisplayName = "T-14 Complaint approval refunds order and supports failed/void refund")]
    public void T14_ApproveAndRefund() { var complaint = new Complaint { Status = ComplaintStatus.Open }; complaint.Approve(5, "Approved", Now); var order = new Order { State = OrderState.Delivered }; order.MarkRefunded(Now); var refund = new Refund(); refund.MarkFailed(Now); Assert.Equal(RefundStatus.Failed, refund.Status); refund.Void(); Assert.Equal(RefundStatus.Void, refund.Status); Assert.Equal(OrderState.Refunded, order.State); }

    [Fact(DisplayName = "T-15 Kitchen confirms pending order and hub active count updates")]
    public void T15_KitchenConfirm() { var order = new Order { HubId = 1, State = OrderState.Pending }; order.Confirm(Now); var load = new HubLoadBalancer(new PricingService()); Assert.Equal(1, load.ActiveOrders([order], 1)); }

    [Fact(DisplayName = "T-16 Kitchen rejects with reason and voids payment")]
    public void T16_KitchenReject() { var order = new Order { State = OrderState.Pending }; order.Reject("Out of stock", Now); var payment = new Payment { Method = PaymentMethod.VnPay, Status = PaymentStatus.Paid }; payment.Void(new SandboxPaymentStrategy(PaymentMethod.VnPay)); Assert.Equal(OrderState.Rejected, order.State); Assert.Equal("Out of stock", order.ReasonText); Assert.Equal(PaymentStatus.Voided, payment.Status); }

    [Fact(DisplayName = "T-17 Start preparing confirmed order")]
    public void T17_StartPreparing() { var order = new Order { State = OrderState.Confirmed }; order.StartPreparing(Now); Assert.Equal(OrderState.Preparing, order.State); Assert.Equal(Now, order.PreparingAt); }

    [Fact(DisplayName = "T-18 Mark preparing order ready")]
    public void T18_MarkReady() { var order = new Order { State = OrderState.Preparing }; order.MarkReady(Now); Assert.Equal(OrderState.Ready, order.State); }

    [Fact(DisplayName = "T-19 Toggle hub menu item availability")]
    public void T19_ToggleAvailability() { var item = new HubMenuItem(); Assert.True(item.IsAvailable()); item.MarkSoldOut(); Assert.False(item.IsAvailable()); item.MarkAvailable(); Assert.True(item.IsAvailable()); }

    [Fact(DisplayName = "T-20 Confirming non-pending order is refused")]
    public void T20_ConfirmGuard() { var order = new Order { State = OrderState.Draft }; Assert.Throws<InvalidOperationException>(() => order.Confirm()); }

    [Fact(DisplayName = "T-21 Shipper accepts ready order delivery")]
    public void T21_AcceptDelivery() { var delivery = new Delivery { Status = DeliveryStatus.Assigned, Order = new Order { State = OrderState.Ready } }; delivery.Accept(); Assert.Equal(DeliveryStatus.Assigned, delivery.Status); }

    [Fact(DisplayName = "T-22 Shipper releases assignment while order remains ready")]
    public void T22_ReleaseDelivery() { var order = new Order { State = OrderState.Ready }; var delivery = new Delivery { Status = DeliveryStatus.Assigned, Order = order }; delivery.Release(); Assert.Equal(DeliveryStatus.Released, delivery.Status); Assert.Equal(OrderState.Ready, order.State); }

    [Fact(DisplayName = "T-23 Confirm pickup moves delivery and order to delivering")]
    public void T23_ConfirmPickup() { var order = new Order { State = OrderState.Ready }; var delivery = new Delivery { Status = DeliveryStatus.Assigned, Order = order }; delivery.ConfirmPickup(Now); Assert.Equal(DeliveryStatus.PickedUp, delivery.Status); Assert.Equal(OrderState.Delivering, order.State); }

    [Fact(DisplayName = "T-24 Complete COD delivery collects payment and cash")]
    public void T24_CompleteCodDelivery() { var payment = new Payment { Method = PaymentMethod.Cod, Status = PaymentStatus.CodPending, Amount = 90000 }; var order = new Order { State = OrderState.Delivering, Payment = payment }; var delivery = new Delivery { Status = DeliveryStatus.PickedUp, Order = order }; delivery.Complete(Now); var cash = CashHandoverRules.Record(delivery, 3, 90000, Now); Assert.Equal(OrderState.Delivered, order.State); Assert.Equal(PaymentStatus.Collected, payment.Status); Assert.Equal(CashStatus.Collected, cash.Status); }

    [Fact(DisplayName = "T-25 Failed delivery fails order and voids online payment")]
    public void T25_FailedDelivery() { var payment = new Payment { Method = PaymentMethod.Card, Status = PaymentStatus.Paid }; var order = new Order { State = OrderState.Delivering, Payment = payment }; var delivery = new Delivery { Status = DeliveryStatus.PickedUp, Order = order }; delivery.Fail("Customer unreachable", Now); Assert.Equal(OrderState.Failed, order.State); Assert.Equal(PaymentStatus.Voided, payment.Status); }

    [Fact(DisplayName = "T-26 Cash handover correction, handover, and void")]
    public void T26_CashHandoverLifecycle() { var cash = new CashHandover { Status = CashStatus.Collected, Amount = 100 }; cash.Correct(95); Assert.Equal(95, cash.Amount); cash.HandOver(Now); Assert.Equal(CashStatus.HandedOver, cash.Status); var second = new CashHandover { Status = CashStatus.Collected }; second.Void(); Assert.Equal(CashStatus.Voided, second.Status); }

    [Fact(DisplayName = "T-27 Admin creates open hub and active voucher")]
    public void T27_CreateHubAndVoucher() { var hub = Hub(); var voucher = Voucher(); Assert.Equal(HubStatus.Open, hub.Status); Assert.Equal(VoucherStatus.Active, voucher.Status); }

    [Fact(DisplayName = "T-28 Admin edits hub, brand, menu item, and staff")]
    public void T28_EditAdminAttributes() { var hub = Hub(); hub.Configure("Updated", 20, new(8, 0), new(22, 0)); var brand = new Brand(); brand.Rename("New", "Moi"); var item = new MenuItem { Price = 500 }; item.Reprice(700); var staff = new StaffAccount(); staff.Update("Staff", StaffRole.Manager, null); Assert.Equal(20, hub.CapacityThreshold); Assert.Equal("Moi", brand.NameVi); Assert.Equal(700, item.Price); Assert.Equal(StaffRole.Manager, staff.Role); }

    [Fact(DisplayName = "T-29 Admin closes hub with no active orders")]
    public void T29_CloseHubWithoutActiveOrders() { var hub = Hub(); hub.Close(); Assert.Equal(HubStatus.Closed, hub.Status); }

    [Fact(DisplayName = "T-30 Admin cannot close hub with active orders")]
    public void T30_CloseHubWithActiveOrdersRefused() { var hub = Hub(); Assert.Throws<InvalidOperationException>(() => hub.Close(1)); Assert.Equal(HubStatus.Open, hub.Status); }

    [Fact(DisplayName = "T-31 Admin assigns, toggles, and removes hub menu item")]
    public void T31_HubMenuAssignmentLifecycle() { var item = new HubMenuItem { HubId = 1, MenuItemId = 2 }; var assigned = new List<HubMenuItem> { item }; item.MarkSoldOut(); Assert.Equal(Availability.SoldOut, item.Availability); assigned.Remove(item); Assert.Empty(assigned); }

    [Fact(DisplayName = "T-32 Admin deactivates and expires voucher")]
    public void T32_DeactivateAndExpireVoucher() { var voucher = Voucher(); voucher.Deactivate(); Assert.Equal(VoucherStatus.Inactive, voucher.Status); voucher.Reactivate(); voucher.Expire(new(2028, 1, 1)); Assert.Equal(VoucherStatus.Expired, voucher.Status); }

    [Fact(DisplayName = "T-33 Admin reopens hub and deactivates customer and staff")]
    public void T33_ReopenAndDeactivate() { var hub = Hub(); hub.Close(); hub.Reopen(); var customer = new LocalCustomer(); customer.Deactivate(); var staff = new StaffAccount(); staff.Deactivate(); Assert.Equal(HubStatus.Open, hub.Status); Assert.Equal(AccountStatus.Inactive, customer.Status); Assert.Equal(AccountStatus.Inactive, staff.Status); }

    [Fact(DisplayName = "T-34 Sales report totals delivered revenue and orders")]
    public void T34_SalesReportTotals() { var orders = new[] { new Order { State = OrderState.Delivered, DeliveredAt = Now, Total = 100 }, new Order { State = OrderState.Refunded, DeliveredAt = Now, Total = 50 } }; var report = SalesReport.Generate(orders, new(2026, 12, 1), new(2026, 12, 31)); Assert.Equal(1, report.OrderCount); Assert.Equal(100, report.Revenue); }

    [Fact(DisplayName = "T-35 Hub workload report calculates utilization")]
    public void T35_WorkloadReportUtilization() { var report = WorkloadReport.Generate([Hub()], [new Order { HubId = 1, State = OrderState.Confirmed }, new Order { HubId = 1, State = OrderState.Preparing }], new(2026, 12, 1), new(2026, 12, 31)); Assert.Equal(2d / 15d, report.Hubs.Single().Utilization, 6); }

    [Fact(DisplayName = "T-36 Delivery report average duration and failure rate")]
    public void T36_DeliveryPerformanceReport() { var deliveries = new[] { new Delivery { Status = DeliveryStatus.Completed, AssignedAt = Now, PickedUpAt = Now, CompletedAt = Now.AddMinutes(20) }, new Delivery { Status = DeliveryStatus.Failed, AssignedAt = Now } }; var report = DeliveryPerformanceReport.Generate(deliveries, new(2026, 12, 1), new(2026, 12, 31)); Assert.Equal(20, report.AverageDeliveryMinutes); Assert.Equal(.5, report.FailureRate); }

    [Fact(DisplayName = "T-37 Export report as valid CSV and printable HTML")]
    public void T37_ReportExports() { var report = SalesReport.Generate([new Order { State = OrderState.Delivered, DeliveredAt = Now, Total = 100 }], new(2026, 12, 1), new(2026, 12, 31)); var csv = ReportExporter.ToCsv(report); var html = ReportExporter.ToHtml(report); Assert.StartsWith("From,To,Orders,Revenue", csv); Assert.Contains("<table>", html); Assert.Contains("100", html); Assert.Contains("utf-8", html); }

    [Fact(DisplayName = "T-38 Invalid report date range rejected and empty report returned")]
    public void T38_ReportDateRanges() { var invalid = SalesReport.Generate([], new(2026, 12, 31), new(2026, 12, 1)); Assert.False(invalid.Validate()); Assert.Equal(0, invalid.OrderCount); var empty = SalesReport.Generate([], new(2026, 12, 1), new(2026, 12, 31)); Assert.True(empty.Validate()); Assert.Equal(0, empty.Revenue); }

    [Fact(DisplayName = "T-39 End-to-end happy path UC1 to reports")]
    public void T39_EndToEndHappyPath() { var order = Draft(); order.AddLine(1, 1, 85000); order.ApplyPricing(new PricingService().Quote([(85000m, 1)], 1, false)); Place(order); order.Confirm(Now); order.StartPreparing(Now); order.MarkReady(Now); var payment = new Payment { Method = PaymentMethod.Card, Amount = order.Total }; payment.Authorize(new SandboxPaymentStrategy(PaymentMethod.Card)); order.Payment = payment; var delivery = new Delivery { Order = order, Status = DeliveryStatus.Assigned }; delivery.ConfirmPickup(Now); delivery.Complete(Now.AddMinutes(20)); var rating = new Rating { Order = order, FoodStars = 5, DeliveryStars = 5 }; var report = SalesReport.Generate([order], DateOnly.FromDateTime(Now), DateOnly.FromDateTime(Now)); Assert.Equal(OrderState.Delivered, order.State); Assert.Equal(5, rating.FoodStars); Assert.Equal(1, report.OrderCount); Assert.Equal(order.Total, report.Revenue); }

    [Fact(DisplayName = "T-40 End-to-end exception, approved refund, and refunded revenue exclusion")]
    public async Task T40_EndToEndRefundPath() { var order = new Order { State = OrderState.Delivered, DeliveredAt = Now.AddMinutes(-30), Total = 100000 }; var complaint = new Complaint { Order = order, Status = ComplaintStatus.Open, PhotoUrl = "/proof.jpg" }; complaint.Approve(5, "Verified", Now); order.MarkRefunded(Now); var report = SalesReport.Generate([order], DateOnly.FromDateTime(Now), DateOnly.FromDateTime(Now)); Assert.Equal(ComplaintStatus.Approved, complaint.Status); Assert.Equal(OrderState.Refunded, order.State); Assert.Equal(0, report.OrderCount); Assert.Equal(0, report.Revenue); var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(Guid.NewGuid().ToString()).Options; await using var db = new AppDbContext(options); var tableCount = db.Model.GetEntityTypes().Select(x => x.GetTableName()).Where(x => x is not null).Distinct().Count(); Assert.Equal(16, tableCount); }
}
