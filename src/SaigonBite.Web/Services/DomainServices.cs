using SaigonBite.Web.Domain;

namespace SaigonBite.Web.Services;

public sealed record PriceQuote(decimal Subtotal, decimal QuietHubDiscount, decimal VoucherDiscount, decimal DeliveryFee, decimal Total, double DistanceKm);
public sealed class PricingService
{
    public const double MaxDeliveryDistanceKm = 10;
    public double DistanceKm(double lat1, double lon1, double lat2, double lon2)
    {
        static double Rad(double value) => value * Math.PI / 180;
        var dLat = Rad(lat2 - lat1); var dLon = Rad(lon2 - lon1);
        var a = Math.Pow(Math.Sin(dLat / 2), 2) + Math.Cos(Rad(lat1)) * Math.Cos(Rad(lat2)) * Math.Pow(Math.Sin(dLon / 2), 2);
        return 6371 * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
    }
    public decimal DeliveryFee(double distanceKm)
    {
        if (distanceKm < 0 || distanceKm > MaxDeliveryDistanceKm) throw new InvalidOperationException("Address is outside the 10 km delivery radius.");
        return distanceKm <= 3 ? 15000m : 15000m + (decimal)Math.Ceiling(distanceKm - 3) * 5000m;
    }
    public double DistanceKm(Hub hub, Address address) => DistanceKm(hub.Latitude, hub.Longitude, address.Latitude, address.Longitude);
    public decimal VoucherDiscount(Voucher voucher, decimal subtotal, DateOnly date)
    {
        if (voucher.Status != VoucherStatus.Active || date < voucher.StartDate || date > voucher.ExpiryDate) throw new InvalidOperationException("Voucher is not active.");
        if (subtotal < voucher.MinSpend) throw new InvalidOperationException("Order does not meet the voucher minimum spend.");
        var amount = voucher.DiscountType == DiscountType.Percentage ? subtotal * voucher.DiscountValue / 100m : voucher.DiscountValue;
        if (voucher.MaxDiscount.HasValue) amount = Math.Min(amount, voucher.MaxDiscount.Value);
        return Math.Min(subtotal, decimal.Round(amount, 0, MidpointRounding.AwayFromZero));
    }
    public PriceQuote Quote(IEnumerable<(decimal UnitPrice, int Quantity)> lines, double distanceKm, bool quietHub, Voucher? voucher = null, DateOnly? date = null)
    {
        var items = lines.ToList();
        if (items.Count == 0 || items.Any(x => x.UnitPrice <= 0 || x.Quantity <= 0)) throw new InvalidOperationException("An order needs positive-quantity items.");
        var subtotal = items.Sum(x => x.UnitPrice * x.Quantity);
        if (subtotal < 50000m) throw new InvalidOperationException("Minimum item subtotal is 50,000 VND.");
        var quietDiscount = quietHub ? decimal.Round(subtotal * .15m, 0, MidpointRounding.AwayFromZero) : 0;
        var discountedSubtotal = Math.Max(0, subtotal - quietDiscount);
        var today = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        if (voucher is not null && !voucher.IsApplicable(subtotal, today)) throw new InvalidOperationException("Voucher is not applicable to this order.");
        var voucherDiscount = voucher is null ? 0 : VoucherDiscount(voucher, discountedSubtotal, today);
        var fee = DeliveryFee(distanceKm);
        return new(subtotal, quietDiscount, voucherDiscount, fee, Math.Max(0, discountedSubtotal - voucherDiscount) + fee, distanceKm);
    }
}
public sealed class OrderStateService
{
    private static readonly IReadOnlyDictionary<OrderState, OrderState[]> Allowed = new Dictionary<OrderState, OrderState[]>
    {
        [OrderState.Draft] = [OrderState.Pending, OrderState.Cancelled],
        [OrderState.Pending] = [OrderState.Confirmed, OrderState.Rejected, OrderState.Cancelled],
        [OrderState.Confirmed] = [OrderState.Preparing],
        [OrderState.Preparing] = [OrderState.Ready],
        [OrderState.Ready] = [OrderState.Delivering],
        [OrderState.Delivering] = [OrderState.Delivered, OrderState.Failed],
        [OrderState.Delivered] = [OrderState.Refunded],
        [OrderState.Rejected] = [], [OrderState.Failed] = [], [OrderState.Cancelled] = [], [OrderState.Refunded] = []
    };
    public bool CanTransition(OrderState from, OrderState to) => Allowed[from].Contains(to);
    public void Transition(Order order, OrderState next, DateTime? now = null, string? reason = null)
    {
        if (!CanTransition(order.State, next)) throw new InvalidOperationException($"Cannot move an order from {order.State} to {next}.");
        var at = now ?? DateTime.UtcNow; order.State = next;
        if (next == OrderState.Pending) order.PlacedAt = at;
        if (next == OrderState.Confirmed) order.ConfirmedAt = at;
        if (next == OrderState.Preparing) order.PreparingAt = at;
        if (next == OrderState.Ready) order.ReadyAt = at;
        if (next is OrderState.Delivered or OrderState.Rejected or OrderState.Cancelled or OrderState.Failed or OrderState.Refunded) order.ClosedAt = at;
        if (next == OrderState.Delivered) order.DeliveredAt = at;
        if (!string.IsNullOrWhiteSpace(reason)) order.ReasonText = reason.Trim();
    }
}
public interface IPaymentStrategy
{
    PaymentMethod Method { get; }
    void Authorize(Payment payment);
    void Void(Payment payment);
    void Refund(Payment payment);
    Task<PaymentResult> PayAsync(decimal amount, CancellationToken ct = default);
}
public sealed record PaymentResult(bool Success, string? Reference, string? Error = null);
public sealed class SandboxPaymentStrategy(PaymentMethod method) : IPaymentStrategy
{
    public PaymentMethod Method { get; } = method;
    public void Authorize(Payment payment)
    {
        if (payment.Method != Method || payment.Amount < 0) throw new InvalidOperationException("Payment method or amount is invalid.");
        if (payment.GatewayRef == "SIMULATE_FAIL") { payment.Status = PaymentStatus.Failed; return; }
        payment.GatewayRef ??= $"DEMO-{Method.ToString().ToUpperInvariant()}-{Guid.NewGuid():N}";
        payment.Status = Method == PaymentMethod.Cod ? PaymentStatus.CodPending : PaymentStatus.Paid;
        payment.PaidAt = Method == PaymentMethod.Cod ? null : DateTime.UtcNow;
    }
    public void Void(Payment payment)
    {
        if (payment.Status is PaymentStatus.Collected or PaymentStatus.Refunded) throw new InvalidOperationException("Collected or refunded payment cannot be voided.");
        payment.Status = PaymentStatus.Voided;
    }
    public void Refund(Payment payment)
    {
        if (payment.Status is not (PaymentStatus.Paid or PaymentStatus.Collected)) throw new InvalidOperationException("Only captured payments can be refunded.");
        if (payment.GatewayRef == "SIMULATE_FAIL") { payment.Status = PaymentStatus.Failed; return; }
        payment.Status = PaymentStatus.Refunded;
    }
    public Task<PaymentResult> PayAsync(decimal amount, CancellationToken ct = default)
    {
        if (amount < 0) return Task.FromResult(new PaymentResult(false, null, "Amount must not be negative."));
        var payment = new Payment { Method = Method, Amount = amount };
        Authorize(payment);
        return Task.FromResult(payment.Status == PaymentStatus.Failed ? new PaymentResult(false, payment.GatewayRef, "Sandbox gateway declined payment.") : new PaymentResult(true, payment.GatewayRef));
    }
}
public sealed class PaymentStrategyFactory(IEnumerable<IPaymentStrategy> strategies)
{
    private readonly IReadOnlyDictionary<PaymentMethod, IPaymentStrategy> _strategies = strategies.ToDictionary(strategy => strategy.Method);
    public IPaymentStrategy Create(PaymentMethod method) => _strategies.TryGetValue(method, out var strategy) ? strategy : throw new InvalidOperationException($"No payment strategy is registered for {method}.");
}
public sealed class PaymentService(IEnumerable<IPaymentStrategy> strategies)
{
    private readonly IReadOnlyDictionary<PaymentMethod, IPaymentStrategy> _strategies = strategies.ToDictionary(x => x.Method);
    public Task<PaymentResult> PayAsync(PaymentMethod method, decimal amount, CancellationToken ct = default) => _strategies.TryGetValue(method, out var strategy) ? strategy.PayAsync(amount, ct) : Task.FromResult(new PaymentResult(false, null, "Payment method is unavailable."));
}
public sealed class ComplaintService
{
    public bool CanSubmit(Order order, DateTime now) => order.State == OrderState.Delivered && order.DeliveredAt.HasValue && now >= order.DeliveredAt.Value && now - order.DeliveredAt.Value <= TimeSpan.FromHours(2) && order.Complaint is null;
    public Refund Approve(Complaint complaint, StaffAccount reviewer, Payment payment, DateTime now, string? note = null)
    {
        if (reviewer.Role != StaffRole.OfficeStaff && reviewer.Role != StaffRole.Admin) throw new InvalidOperationException("Only office staff can approve complaints.");
        if (complaint.Status != ComplaintStatus.Open) throw new InvalidOperationException("Complaint is no longer open.");
        if (payment.Amount <= 0) throw new InvalidOperationException("A positive payment is required to refund.");
        complaint.Status = ComplaintStatus.Approved; complaint.ReviewedByStaff = reviewer; complaint.ReviewedByStaffId = reviewer.StaffId; complaint.DecidedAt = now; complaint.DecisionNote = note;
        payment.Status = PaymentStatus.Refunded;
        return new Refund { Complaint = complaint, ComplaintId = complaint.ComplaintId, Payment = payment, PaymentId = payment.PaymentId, Amount = payment.Amount, Status = RefundStatus.Processed, CreatedAt = now, ProcessedAt = now };
    }
}
