using System.ComponentModel.DataAnnotations;
using SaigonBite.Web.Domain;

namespace SaigonBite.Web.ViewModels;

public sealed class AdminRecordInput
{
    public string Section { get; set; } = "hubs";
    public int? Id { get; set; }
    public int? HubId { get; set; }
    public int? MenuItemId { get; set; }
    [StringLength(120)] public string? Name { get; set; }
    [StringLength(200)] public string? Street { get; set; }
    [StringLength(100)] public string? District { get; set; }
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    [Range(1, 100000)] public int CapacityThreshold { get; set; } = 15;
    public TimeOnly OpenTime { get; set; } = new(8, 0);
    public TimeOnly CloseTime { get; set; } = new(22, 0);
    public HubStatus HubStatus { get; set; } = HubStatus.Open;
    [StringLength(120)] public string? NameEn { get; set; }
    [StringLength(120)] public string? NameVi { get; set; }
    [StringLength(80)] public string? Cuisine { get; set; }
    [StringLength(150)] public string? ItemNameEn { get; set; }
    [StringLength(150)] public string? ItemNameVi { get; set; }
    [StringLength(500)] public string? DescriptionEn { get; set; }
    [StringLength(500)] public string? DescriptionVi { get; set; }
    [Range(0, 100000000)] public decimal Price { get; set; }
    public AccountStatus AccountStatus { get; set; } = AccountStatus.Active;
    public Availability Availability { get; set; } = Availability.Available;
    [StringLength(40)] public string? Code { get; set; }
    public DiscountType DiscountType { get; set; }
    [Range(0, 100000000)] public decimal DiscountValue { get; set; }
    [Range(0, 100000000)] public decimal? MaxDiscount { get; set; }
    [Range(0, 100000000)] public decimal MinSpend { get; set; }
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);
    public DateOnly ExpiryDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(1));
    public VoucherStatus VoucherStatus { get; set; } = VoucherStatus.Active;
    [StringLength(120)] public string? FullName { get; set; }
    [StringLength(80)] public string? Username { get; set; }
    [DataType(DataType.Password), MinLength(8)] public string? Password { get; set; }
    public StaffRole Role { get; set; } = StaffRole.OfficeStaff;
    public int? StaffHubId { get; set; }
    [EmailAddress, StringLength(160)] public string? Email { get; set; }
    public Language Language { get; set; } = Language.EN;
    public CustomerType CustomerType { get; set; } = CustomerType.Local;
    [StringLength(20)] public string? MobileNumber { get; set; }
    [StringLength(40)] public string? PassportNumber { get; set; }
    [StringLength(80)] public string? Nationality { get; set; }
}

public sealed class AdminRecordRow
{
    public int Id { get; init; }
    public string Title { get; init; } = "";
    public string Detail { get; init; } = "";
    public string Status { get; init; } = "";
    public int? HubId { get; init; }
    public int? MenuItemId { get; init; }
}

public sealed class AdminMasterViewModel
{
    public string Section { get; init; } = "hubs";
    public string SectionTitle { get; init; } = "Hubs";
    public IReadOnlyList<AdminRecordRow> Rows { get; init; } = [];
    public AdminRecordInput Input { get; init; } = new();
    public IReadOnlyList<Hub> Hubs { get; init; } = [];
    public IReadOnlyList<Brand> Brands { get; init; } = [];
    public IReadOnlyList<MenuItem> MenuItems { get; init; } = [];
    public bool IsEditing => Input.Id.HasValue;
}

public sealed class ReportHubRow
{
    public string HubName { get; init; } = "";
    public int Orders { get; init; }
    public int Delivered { get; init; }
    public decimal Revenue { get; init; }
    public decimal AverageOrder { get; init; }
}

public sealed class ReportDayPoint
{
    public DateOnly Day { get; init; }
    public int Orders { get; init; }
    public decimal Revenue { get; init; }
    public int Deliveries { get; init; }
    public int Failures { get; init; }
    public decimal AverageDeliveryMinutes { get; init; }
}

public sealed class ManagerReportViewModel
{
    public ReportType ReportType { get; init; }
    public DateOnly From { get; init; }
    public DateOnly To { get; init; }
    public int? HubId { get; init; }
    public int? BrandId { get; init; }
    public IReadOnlyList<Hub> Hubs { get; init; } = [];
    public IReadOnlyList<Brand> Brands { get; init; } = [];
    public int Orders { get; init; }
    public int Delivered { get; init; }
    public decimal Revenue { get; init; }
    public decimal AverageOrder { get; init; }
    public decimal DeliveryRate { get; init; }
    public decimal ActiveHubUtilization { get; init; }
    public decimal AverageDeliveryMinutes { get; init; }
    public decimal FailureRate { get; init; }
    public IReadOnlyList<ReportHubRow> HubRows { get; init; } = [];
    public IReadOnlyList<ReportDayPoint> Days { get; init; } = [];
    public IReadOnlyList<(string Label, int Count)> StateBreakdown { get; init; } = [];
    public IReadOnlyList<(string Label, int Count)> PaymentBreakdown { get; init; } = [];
}
