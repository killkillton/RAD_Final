using System.ComponentModel.DataAnnotations;

namespace SaigonBite.Web.Domain;

public enum Language { EN, VN }
public enum AccountStatus { Active, Inactive }
public enum ActiveStatus { Active, Inactive }
public enum AddressType { Home, Office, Hotel }
public enum AddressLabel { Home, Office, Hotel }
public enum CustomerType { Local, Tourist }
public enum ReportType { Sales, Workload, DeliveryPerformance }
public enum HubStatus { Open, Busy, Closed }
public enum StaffRole { KitchenStaff, Shipper, OfficeStaff, Admin, Manager }
public enum Availability { Available, SoldOut }
public enum DiscountType { Percentage, FixedAmount }
public enum VoucherStatus { Active, Inactive, Expired }
public enum OrderState { Draft, Pending, Confirmed, Rejected, Preparing, Ready, Delivering, Delivered, Failed, Cancelled, Refunded }
public enum PaymentMethod { Cod, MoMo, VnPay, Card, PayPal }
public enum PaymentStatus { Initiated, Paid, CodPending, Collected, Failed, Voided, Refunded }
public enum DeliveryStatus { Assigned, PickedUp, Completed, Failed, Released }
public enum CashStatus { Collected, HandedOver, Voided }
public enum HandoverStatus { Collected, HandedOver, Voided }
public enum ComplaintReason { WrongOrder, LateOrder, Other }
public enum ComplaintStatus { Open, Approved, Rejected, Withdrawn }
public enum RefundStatus { Pending, Processed, Failed, Void }

public abstract class Customer
{
    public int CustomerId { get; set; }
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    public Language Language { get; set; } = Language.EN;
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<Address> Addresses { get; set; } = new List<Address>();
    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
public sealed class LocalCustomer : Customer { [Required, StringLength(20)] public string MobileNumber { get; set; } = ""; }
public sealed class ForeignTourist : Customer
{
    [Required, StringLength(40)] public string PassportNumber { get; set; } = "";
    [Required, StringLength(80)] public string Nationality { get; set; } = "";
}
public class Address
{
    public int AddressId { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public AddressType Label { get; set; }
    [Required, StringLength(200)] public string Street { get; set; } = "";
    [Required, StringLength(100)] public string Ward { get; set; } = "";
    [Required, StringLength(100)] public string District { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    [StringLength(150)] public string? HotelName { get; set; }
    [StringLength(40)] public string? RoomNumber { get; set; }
}
public class Hub
{
    public int HubId { get; set; }
    [Required, StringLength(120)] public string Name { get; set; } = "";
    [Required, StringLength(200)] public string Street { get; set; } = "";
    [Required, StringLength(100)] public string District { get; set; } = "";
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public int CapacityThreshold { get; set; } = 15;
    public TimeOnly OpenTime { get; set; } = new(8, 0);
    public TimeOnly CloseTime { get; set; } = new(22, 0);
    public HubStatus Status { get; set; } = HubStatus.Open;
    public ICollection<StaffAccount> Staff { get; set; } = new List<StaffAccount>();
    public ICollection<HubMenuItem> MenuItems { get; set; } = new List<HubMenuItem>();
}
public class StaffAccount
{
    public int StaffId { get; set; }
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [Required, StringLength(80)] public string Username { get; set; } = "";
    [Required] public string PasswordHash { get; set; } = "";
    public StaffRole Role { get; set; }
    public int? HubId { get; set; }
    public Hub? Hub { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
}
public class Brand
{
    public int BrandId { get; set; }
    [Required, StringLength(120)] public string NameEn { get; set; } = "";
    [Required, StringLength(120)] public string NameVi { get; set; } = "";
    [Required, StringLength(80)] public string Cuisine { get; set; } = "";
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public ICollection<MenuItem> MenuItems { get; set; } = new List<MenuItem>();
}
public class MenuItem
{
    public int MenuItemId { get; set; }
    public int BrandId { get; set; }
    public Brand? Brand { get; set; }
    [Required, StringLength(150)] public string NameEn { get; set; } = "";
    [Required, StringLength(150)] public string NameVi { get; set; } = "";
    [Required, StringLength(500)] public string DescriptionEn { get; set; } = "";
    [Required, StringLength(500)] public string DescriptionVi { get; set; } = "";
    public decimal Price { get; set; }
    public AccountStatus Status { get; set; } = AccountStatus.Active;
    public ICollection<HubMenuItem> Hubs { get; set; } = new List<HubMenuItem>();
}
public class HubMenuItem
{
    public int HubId { get; set; }
    public Hub? Hub { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }
    public Availability Availability { get; set; } = Availability.Available;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
public class Voucher
{
    public int VoucherId { get; set; }
    [Required, StringLength(40)] public string Code { get; set; } = "";
    public DiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MaxDiscount { get; set; }
    public decimal MinSpend { get; set; }
    public DateOnly StartDate { get; set; }
    public DateOnly ExpiryDate { get; set; }
    public VoucherStatus Status { get; set; } = VoucherStatus.Active;
}
public class Order
{
    public int OrderId { get; set; }
    [Required, StringLength(30)] public string OrderNo { get; set; } = "";
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int HubId { get; set; }
    public Hub? Hub { get; set; }
    public int AddressId { get; set; }
    public Address? Address { get; set; }
    public int? VoucherId { get; set; }
    public Voucher? Voucher { get; set; }
    public OrderState State { get; set; } = OrderState.Draft;
    public DateTime? PlacedAt { get; set; }
    public DateTime? ConfirmedAt { get; set; }
    public DateTime? PreparingAt { get; set; }
    public DateTime? ReadyAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? ClosedAt { get; set; }
    public decimal Subtotal { get; set; }
    public decimal QuietHubDiscount { get; set; }
    public decimal VoucherDiscount { get; set; }
    public decimal DeliveryFee { get; set; }
    public decimal Total { get; set; }
    public double DistanceKm { get; set; }
    [StringLength(500)] public string? ReasonText { get; set; }
    public ICollection<OrderLine> Lines { get; set; } = new List<OrderLine>();
    public Payment? Payment { get; set; }
    public ICollection<Delivery> Deliveries { get; set; } = new List<Delivery>();
    public Rating? Rating { get; set; }
    public Complaint? Complaint { get; set; }
}
public class OrderLine
{
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int LineNo { get; set; }
    public int MenuItemId { get; set; }
    public MenuItem? MenuItem { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    [StringLength(250)] public string? Note { get; set; }
}
public class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public PaymentMethod Method { get; set; }
    public decimal Amount { get; set; }
    public PaymentStatus Status { get; set; } = PaymentStatus.Initiated;
    [StringLength(100)] public string? GatewayRef { get; set; }
    public DateTime? PaidAt { get; set; }
}
public class Delivery
{
    public int DeliveryId { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int ShipperId { get; set; }
    public StaffAccount? Shipper { get; set; }
    public DeliveryStatus Status { get; set; } = DeliveryStatus.Assigned;
    public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
    public DateTime? PickedUpAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    [StringLength(500)] public string? FailureReason { get; set; }
}
public class CashHandover
{
    public int HandoverId { get; set; }
    public int DeliveryId { get; set; }
    public Delivery? Delivery { get; set; }
    public int ShipperId { get; set; }
    public StaffAccount? Shipper { get; set; }
    public decimal Amount { get; set; }
    public CashStatus Status { get; set; } = CashStatus.Collected;
    public DateTime CollectedAt { get; set; } = DateTime.UtcNow;
    public DateTime? HandedOverAt { get; set; }
}
public class Rating
{
    public int RatingId { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int FoodStars { get; set; }
    public int DeliveryStars { get; set; }
    [StringLength(500)] public string? Comment { get; set; }
    public DateTime RatedAt { get; set; } = DateTime.UtcNow;
}
public class Complaint
{
    public int ComplaintId { get; set; }
    public int OrderId { get; set; }
    public Order? Order { get; set; }
    public int CustomerId { get; set; }
    public Customer? Customer { get; set; }
    public int? ReviewedByStaffId { get; set; }
    public StaffAccount? ReviewedByStaff { get; set; }
    public ComplaintReason Reason { get; set; }
    [Required, StringLength(500)] public string Description { get; set; } = "";
    [Required, StringLength(300)] public string PhotoUrl { get; set; } = "";
    public ComplaintStatus Status { get; set; } = ComplaintStatus.Open;
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAt { get; set; }
    [StringLength(500)] public string? DecisionNote { get; set; }
    public Refund? Refund { get; set; }
}
public class Refund
{
    public int RefundId { get; set; }
    public int ComplaintId { get; set; }
    public Complaint? Complaint { get; set; }
    public int PaymentId { get; set; }
    public Payment? Payment { get; set; }
    public decimal Amount { get; set; }
    public RefundStatus Status { get; set; } = RefundStatus.Pending;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }
}
