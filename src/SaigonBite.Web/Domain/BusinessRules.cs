using System.Globalization;
using System.Net;
using System.Text;
using Microsoft.AspNetCore.Identity;
using SaigonBite.Web.Services;

namespace SaigonBite.Web.Domain;

public static class CustomerRules
{
    public static bool Authenticate(this Customer customer, string password) => customer.Status == AccountStatus.Active && new PasswordHasher<Customer>().VerifyHashedPassword(customer, customer.PasswordHash, password) != PasswordVerificationResult.Failed;
    public static void UpdateProfile(this Customer customer, string fullName, Language language)
    {
        if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("A name is required.", nameof(fullName));
        customer.FullName = fullName.Trim(); customer.Language = language;
    }
    public static void Deactivate(this Customer customer) => customer.Status = AccountStatus.Inactive;
}

public static class HubRules
{
    public static bool IsOpenAt(this Hub hub, DateTime time) => hub.Status != HubStatus.Closed && TimeOnly.FromDateTime(time) >= hub.OpenTime && TimeOnly.FromDateTime(time) < hub.CloseTime;
    public static void UpdateStatus(this Hub hub, int activeOrders) { if (activeOrders < 0) throw new ArgumentOutOfRangeException(nameof(activeOrders)); if (hub.Status != HubStatus.Closed) hub.Status = activeOrders >= hub.CapacityThreshold ? HubStatus.Busy : HubStatus.Open; }
    public static void Configure(this Hub hub, string name, int capacityThreshold, TimeOnly openTime, TimeOnly closeTime) { if (string.IsNullOrWhiteSpace(name) || capacityThreshold < 1 || closeTime <= openTime) throw new ArgumentException("Invalid hub configuration."); hub.Name = name.Trim(); hub.CapacityThreshold = capacityThreshold; hub.OpenTime = openTime; hub.CloseTime = closeTime; }
    public static void Close(this Hub hub) => hub.Status = HubStatus.Closed;
    public static void Close(this Hub hub, int activeOrders) { if (activeOrders > 0) throw new InvalidOperationException("A hub with active orders cannot be closed."); hub.Close(); }
    public static void Reopen(this Hub hub) => hub.Status = HubStatus.Open;
}

public static class StaffRules
{
    public static void Update(this StaffAccount staff, string fullName, StaffRole role, int? hubId) { if (string.IsNullOrWhiteSpace(fullName)) throw new ArgumentException("A name is required."); staff.FullName = fullName.Trim(); staff.Role = role; staff.HubId = hubId; }
    public static void Deactivate(this StaffAccount staff) => staff.Status = AccountStatus.Inactive;
}
public static class BrandRules { public static void Rename(this Brand brand, string en, string vi) { if (string.IsNullOrWhiteSpace(en) || string.IsNullOrWhiteSpace(vi)) throw new ArgumentException("Both names are required."); brand.NameEn = en.Trim(); brand.NameVi = vi.Trim(); } public static void Deactivate(this Brand brand) => brand.Status = AccountStatus.Inactive; }
public static class MenuItemRules { public static void Reprice(this MenuItem item, decimal price) { if (price <= 0) throw new ArgumentOutOfRangeException(nameof(price)); item.Price = price; } public static void Deactivate(this MenuItem item) => item.Status = AccountStatus.Inactive; }
public static class HubMenuItemRules { public static bool IsAvailable(this HubMenuItem item) => item.Availability == Availability.Available; public static void MarkSoldOut(this HubMenuItem item) { item.Availability = Availability.SoldOut; item.UpdatedAt = DateTime.UtcNow; } public static void MarkAvailable(this HubMenuItem item) { item.Availability = Availability.Available; item.UpdatedAt = DateTime.UtcNow; } }
public static class VoucherRules
{
    public static bool IsApplicable(this Voucher voucher, decimal subtotal, DateOnly today) => voucher.Status == VoucherStatus.Active && today >= voucher.StartDate && today <= voucher.ExpiryDate && subtotal >= voucher.MinSpend;
    public static decimal CalculateDiscount(this Voucher voucher, decimal baseAmount) { if (baseAmount < 0) throw new ArgumentOutOfRangeException(nameof(baseAmount)); var amount = voucher.DiscountType == DiscountType.Percentage ? baseAmount * voucher.DiscountValue / 100m : voucher.DiscountValue; if (voucher.MaxDiscount.HasValue) amount = Math.Min(amount, voucher.MaxDiscount.Value); return Math.Min(baseAmount, decimal.Round(amount, 0, MidpointRounding.AwayFromZero)); }
    public static void Deactivate(this Voucher voucher) => voucher.Status = VoucherStatus.Inactive;
    public static void Reactivate(this Voucher voucher) => voucher.Status = VoucherStatus.Active;
    public static void Expire(this Voucher voucher, DateOnly today) { if (today > voucher.ExpiryDate) voucher.Status = VoucherStatus.Expired; }
}

public static class OrderRules
{
    private static readonly IReadOnlyDictionary<OrderState, OrderState[]> Allowed = new Dictionary<OrderState, OrderState[]>
    {
        [OrderState.Draft] = [OrderState.Pending, OrderState.Cancelled], [OrderState.Pending] = [OrderState.Confirmed, OrderState.Rejected, OrderState.Cancelled],
        [OrderState.Confirmed] = [OrderState.Preparing], [OrderState.Preparing] = [OrderState.Ready], [OrderState.Ready] = [OrderState.Delivering],
        [OrderState.Delivering] = [OrderState.Delivered, OrderState.Failed], [OrderState.Delivered] = [OrderState.Refunded],
        [OrderState.Rejected] = [], [OrderState.Failed] = [], [OrderState.Cancelled] = [], [OrderState.Refunded] = []
    };
    public static void AddLine(this Order order, int menuItemId, int quantity, decimal unitPrice, string? note = null) { if (order.State != OrderState.Draft || quantity < 1 || unitPrice < 0) throw new InvalidOperationException("Only valid lines can be added to a draft."); var line = order.Lines.FirstOrDefault(x => x.MenuItemId == menuItemId); if (line is null) order.Lines.Add(new OrderLine { Order = order, OrderId = order.OrderId, LineNo = order.Lines.Count == 0 ? 1 : order.Lines.Max(x => x.LineNo) + 1, MenuItemId = menuItemId, Quantity = quantity, UnitPrice = unitPrice, Note = note }); else line.Quantity += quantity; }
    public static void ChangeQuantity(this Order order, int lineNo, int quantity) { var line = order.Lines.SingleOrDefault(x => x.LineNo == lineNo) ?? throw new InvalidOperationException("Order line not found."); if (order.State != OrderState.Draft || quantity < 1) throw new InvalidOperationException("Invalid draft quantity change."); line.Quantity = quantity; }
    public static void RemoveLine(this Order order, int lineNo) { if (order.State != OrderState.Draft) throw new InvalidOperationException("Only draft lines may be removed."); var line = order.Lines.SingleOrDefault(x => x.LineNo == lineNo) ?? throw new InvalidOperationException("Order line not found."); order.Lines.Remove(line); }
    public static void ApplyPricing(this Order order, PriceQuote quote) { if (order.State != OrderState.Draft) throw new InvalidOperationException("Only drafts may be repriced."); order.Subtotal = quote.Subtotal; order.QuietHubDiscount = quote.QuietHubDiscount; order.VoucherDiscount = quote.VoucherDiscount; order.DeliveryFee = quote.DeliveryFee; order.Total = quote.Total; order.DistanceKm = quote.DistanceKm; }
    public static void Place(this Order order, DateTime? now = null) => Move(order, OrderState.Pending, now);
    public static void Cancel(this Order order, DateTime? now = null) => Move(order, OrderState.Cancelled, now);
    public static void Confirm(this Order order, DateTime? now = null) => Move(order, OrderState.Confirmed, now);
    public static void Reject(this Order order, string reason, DateTime? now = null) => Move(order, OrderState.Rejected, now, reason);
    public static void StartPreparing(this Order order, DateTime? now = null) => Move(order, OrderState.Preparing, now);
    public static void MarkReady(this Order order, DateTime? now = null) => Move(order, OrderState.Ready, now);
    public static void MarkDelivering(this Order order, DateTime? now = null) => Move(order, OrderState.Delivering, now);
    public static void MarkDelivered(this Order order, DateTime? now = null) => Move(order, OrderState.Delivered, now);
    public static void MarkFailed(this Order order, string reason, DateTime? now = null) => Move(order, OrderState.Failed, now, reason);
    public static void MarkRefunded(this Order order, DateTime? now = null) => Move(order, OrderState.Refunded, now);
    private static void Move(Order order, OrderState next, DateTime? now, string? reason = null) { if (!Allowed[order.State].Contains(next)) throw new InvalidOperationException($"Cannot move {order.State} to {next}."); var at = now ?? DateTime.UtcNow; order.State = next; if (next == OrderState.Pending) order.PlacedAt = at; if (next == OrderState.Confirmed) order.ConfirmedAt = at; if (next == OrderState.Preparing) order.PreparingAt = at; if (next == OrderState.Ready) order.ReadyAt = at; if (next == OrderState.Delivered) order.DeliveredAt = at; if (next is OrderState.Cancelled or OrderState.Rejected or OrderState.Delivered or OrderState.Failed or OrderState.Refunded) order.ClosedAt = at; if (reason is not null) order.ReasonText = reason.Trim(); }
}

public static class OrderLineRules { public static decimal LineTotal(this OrderLine line) { if (line.Quantity < 0 || line.UnitPrice < 0) throw new InvalidOperationException("Invalid order line."); return line.Quantity * line.UnitPrice; } }
public static class PaymentRules
{
    public static void Authorize(this Payment payment, IPaymentStrategy strategy) { if (payment.Status != PaymentStatus.Initiated) throw new InvalidOperationException("Payment is not awaiting authorization."); strategy.Authorize(payment); }
    public static void Void(this Payment payment, IPaymentStrategy strategy) => strategy.Void(payment);
    public static void Refund(this Payment payment, IPaymentStrategy strategy) => strategy.Refund(payment);
    public static void MarkCollected(this Payment payment) { if (payment.Method != PaymentMethod.Cod || payment.Status != PaymentStatus.CodPending) throw new InvalidOperationException("Only pending COD payments can be collected."); payment.Status = PaymentStatus.Collected; payment.PaidAt = DateTime.UtcNow; }
}
public static class DeliveryRules
{
    public static void Accept(this Delivery delivery) { if (delivery.Status != DeliveryStatus.Assigned) throw new InvalidOperationException("Delivery is not assignable."); }
    public static void ConfirmPickup(this Delivery delivery, DateTime? now = null) { if (delivery.Status != DeliveryStatus.Assigned) throw new InvalidOperationException("Delivery is not assigned."); delivery.Status = DeliveryStatus.PickedUp; delivery.PickedUpAt = now ?? DateTime.UtcNow; delivery.Order?.MarkDelivering(now); }
    public static void Release(this Delivery delivery) { if (delivery.Status != DeliveryStatus.Assigned) throw new InvalidOperationException("Only assigned deliveries can be released."); delivery.Status = DeliveryStatus.Released; }
    public static void Complete(this Delivery delivery, DateTime? now = null) { if (delivery.Status != DeliveryStatus.PickedUp) throw new InvalidOperationException("Delivery must be picked up first."); delivery.Status = DeliveryStatus.Completed; delivery.CompletedAt = now ?? DateTime.UtcNow; delivery.Order?.MarkDelivered(now); if (delivery.Order?.Payment?.Method == PaymentMethod.Cod) delivery.Order.Payment.MarkCollected(); }
    public static void Fail(this Delivery delivery, string reason, DateTime? now = null) { if (delivery.Status != DeliveryStatus.PickedUp || string.IsNullOrWhiteSpace(reason)) throw new InvalidOperationException("A picked-up delivery and failure reason are required."); delivery.Status = DeliveryStatus.Failed; delivery.FailureReason = reason.Trim(); delivery.CompletedAt = now ?? DateTime.UtcNow; delivery.Order?.MarkFailed(reason, now); if (delivery.Order?.Payment is { Method: not PaymentMethod.Cod } payment) payment.Status = PaymentStatus.Voided; }
}
public static class CashHandoverRules
{
    public static CashHandover Record(Delivery delivery, int shipperId, decimal amount, DateTime? now = null) { if (delivery.Status != DeliveryStatus.Completed || amount < 0 || delivery.Order?.Payment?.Method != PaymentMethod.Cod) throw new InvalidOperationException("Cash is recorded only for completed COD deliveries."); return new CashHandover { Delivery = delivery, DeliveryId = delivery.DeliveryId, ShipperId = shipperId, Amount = amount, Status = CashStatus.Collected, CollectedAt = now ?? DateTime.UtcNow }; }
    public static void Correct(this CashHandover handover, decimal amount) { if (handover.Status != CashStatus.Collected || amount < 0) throw new InvalidOperationException("Collected cash may be corrected to a non-negative amount."); handover.Amount = amount; }
    public static void Void(this CashHandover handover) { if (handover.Status != CashStatus.Collected) throw new InvalidOperationException("Only collected handovers may be voided."); handover.Status = CashStatus.Voided; }
    public static void HandOver(this CashHandover handover, DateTime? now = null) { if (handover.Status != CashStatus.Collected) throw new InvalidOperationException("Only collected cash can be handed over."); handover.Status = CashStatus.HandedOver; handover.HandedOverAt = now ?? DateTime.UtcNow; }
}
public static class RatingRules
{
    public static void Edit(this Rating rating, int foodStars, int deliveryStars, string? comment) { if (foodStars is < 1 or > 5 || deliveryStars is < 1 or > 5) throw new ArgumentOutOfRangeException(nameof(foodStars), "Ratings must be between 1 and 5."); rating.FoodStars = foodStars; rating.DeliveryStars = deliveryStars; rating.Comment = comment?.Trim(); rating.RatedAt = DateTime.UtcNow; }
}
public static class ComplaintRules
{
    public static bool CanSubmit(this Order order, DateTime now, string? photoUrl) => order.State == OrderState.Delivered && order.DeliveredAt is { } delivered && now >= delivered && now - delivered <= TimeSpan.FromHours(2) && order.Complaint is null && !string.IsNullOrWhiteSpace(photoUrl);
    public static void Approve(this Complaint complaint, int staffId, string? note, DateTime? now = null) { EnsureOpen(complaint); complaint.Status = ComplaintStatus.Approved; complaint.ReviewedByStaffId = staffId; complaint.DecisionNote = note?.Trim(); complaint.DecidedAt = now ?? DateTime.UtcNow; }
    public static void Reject(this Complaint complaint, int staffId, string? note, DateTime? now = null) { EnsureOpen(complaint); complaint.Status = ComplaintStatus.Rejected; complaint.ReviewedByStaffId = staffId; complaint.DecisionNote = note?.Trim(); complaint.DecidedAt = now ?? DateTime.UtcNow; }
    public static void Withdraw(this Complaint complaint, DateTime? now = null) { EnsureOpen(complaint); complaint.Status = ComplaintStatus.Withdrawn; complaint.DecidedAt = now ?? DateTime.UtcNow; }
    private static void EnsureOpen(Complaint complaint) { if (complaint.Status != ComplaintStatus.Open) throw new InvalidOperationException("Complaint is not open."); }
}
public static class RefundRules { public static void MarkProcessed(this Refund refund, DateTime? now = null) { if (refund.Status != RefundStatus.Pending) throw new InvalidOperationException("Refund is not pending."); refund.Status = RefundStatus.Processed; refund.ProcessedAt = now ?? DateTime.UtcNow; } public static void MarkFailed(this Refund refund, DateTime? now = null) { if (refund.Status != RefundStatus.Pending) throw new InvalidOperationException("Refund is not pending."); refund.Status = RefundStatus.Failed; refund.ProcessedAt = now ?? DateTime.UtcNow; } public static void Void(this Refund refund) { if (refund.Status is RefundStatus.Processed or RefundStatus.Void) throw new InvalidOperationException("Refund cannot be voided."); refund.Status = RefundStatus.Void; } }

public sealed class HubLoadBalancer(PricingService pricing)
{
    public int ActiveOrders(IEnumerable<Order> orders, int hubId) => orders.Count(o => o.HubId == hubId && o.State is OrderState.Confirmed or OrderState.Preparing);
    public bool IsBusy(Hub hub, int activeOrders) => activeOrders >= hub.CapacityThreshold;
    public IReadOnlyList<(Hub Hub, double DistanceKm)> SuggestQuieterHubs(Address address, Hub busyHub, IEnumerable<Hub> hubs, IReadOnlyDictionary<int, int> activeCounts) => hubs.Where(h => h.HubId != busyHub.HubId && h.Status == HubStatus.Open && !IsBusy(h, activeCounts.GetValueOrDefault(h.HubId))).Select(h => (Hub: h, DistanceKm: pricing.DistanceKm(h.Latitude, h.Longitude, address.Latitude, address.Longitude))).Where(x => x.DistanceKm <= PricingService.MaxDeliveryDistanceKm).OrderBy(x => x.DistanceKm).ToArray();
}

public sealed record SalesReport(DateOnly From, DateOnly To, int OrderCount, decimal Revenue)
{
    public bool Validate() => From <= To;
    public static SalesReport Generate(IEnumerable<Order> orders, DateOnly from, DateOnly to) { if (from > to) return new(from, to, 0, 0); var included = orders.Where(o => o.State == OrderState.Delivered && o.DeliveredAt is { } at && DateOnly.FromDateTime(at) >= from && DateOnly.FromDateTime(at) <= to).ToArray(); return new(from, to, included.Length, included.Sum(o => o.Total)); }
}
public sealed record WorkloadRow(int HubId, int ActiveOrders, int CapacityThreshold, double Utilization);
public sealed record WorkloadReport(DateOnly From, DateOnly To, IReadOnlyList<WorkloadRow> Hubs) { public bool Validate() => From <= To; public static WorkloadReport Generate(IEnumerable<Hub> hubs, IEnumerable<Order> orders, DateOnly from, DateOnly to) => new(from, to, hubs.Select(h => { var count = orders.Count(o => o.HubId == h.HubId && o.State is OrderState.Confirmed or OrderState.Preparing); return new WorkloadRow(h.HubId, count, h.CapacityThreshold, h.CapacityThreshold == 0 ? 0 : (double)count / h.CapacityThreshold); }).ToArray()); }
public sealed record DeliveryPerformanceReport(DateOnly From, DateOnly To, double AverageDeliveryMinutes, double FailureRate, int DeliveryCount)
{
    public bool Validate() => From <= To;
    public static DeliveryPerformanceReport Generate(IEnumerable<Delivery> deliveries, DateOnly from, DateOnly to) { var data = deliveries.Where(d => DateOnly.FromDateTime(d.AssignedAt) >= from && DateOnly.FromDateTime(d.AssignedAt) <= to).ToArray(); var complete = data.Where(d => d.Status == DeliveryStatus.Completed && d.PickedUpAt.HasValue && d.CompletedAt.HasValue).ToArray(); return new(from, to, complete.Length == 0 ? 0 : complete.Average(d => (d.CompletedAt!.Value - d.PickedUpAt!.Value).TotalMinutes), data.Length == 0 ? 0 : (double)data.Count(d => d.Status == DeliveryStatus.Failed) / data.Length, data.Length); }
}
public static class ReportExporter
{
    public static string ToCsv(SalesReport report) => $"From,To,Orders,Revenue{Environment.NewLine}{report.From:yyyy-MM-dd},{report.To:yyyy-MM-dd},{report.OrderCount},{report.Revenue.ToString(CultureInfo.InvariantCulture)}{Environment.NewLine}";
    public static string ToCsv(WorkloadReport report) { var b = new StringBuilder($"HubId,ActiveOrders,CapacityThreshold,Utilization{Environment.NewLine}"); foreach (var row in report.Hubs) b.AppendLine($"{row.HubId},{row.ActiveOrders},{row.CapacityThreshold},{row.Utilization.ToString(CultureInfo.InvariantCulture)}"); return b.ToString(); }
    public static string ToCsv(DeliveryPerformanceReport report) => $"From,To,DeliveryCount,AverageDeliveryMinutes,FailureRate{Environment.NewLine}{report.From:yyyy-MM-dd},{report.To:yyyy-MM-dd},{report.DeliveryCount},{report.AverageDeliveryMinutes.ToString(CultureInfo.InvariantCulture)},{report.FailureRate.ToString(CultureInfo.InvariantCulture)}{Environment.NewLine}";
    public static string ToHtml(SalesReport report) => $"<!doctype html><html lang=\"en\"><meta charset=\"utf-8\"><title>Sales report</title><h1>Sales report</h1><p>{WebUtility.HtmlEncode(report.From.ToString("yyyy-MM-dd"))} – {WebUtility.HtmlEncode(report.To.ToString("yyyy-MM-dd"))}</p><table><tr><th>Orders</th><th>Revenue</th></tr><tr><td>{report.OrderCount}</td><td>{report.Revenue.ToString(CultureInfo.InvariantCulture)}</td></tr></table></html>";
}
public sealed class NotificationService
{
    private readonly List<string> _messages = [];
    public IReadOnlyList<string> Messages => _messages.AsReadOnly();
    public void Notify(string recipient, string message) { if (string.IsNullOrWhiteSpace(recipient) || string.IsNullOrWhiteSpace(message)) throw new ArgumentException("Recipient and message are required."); _messages.Add($"{DateTime.UtcNow:O}|{recipient.Trim()}|{message.Trim()}"); }
}
