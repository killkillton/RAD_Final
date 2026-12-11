using System.ComponentModel.DataAnnotations;
using SaigonBite.Web.Domain;

namespace SaigonBite.Web.ViewModels;
public sealed class LoginViewModel
{
    [Required, Display(Name = "Email or username")] public string UserName { get; set; } = "";
    [Required, DataType(DataType.Password)] public string Password { get; set; } = "";
    public string? ReturnUrl { get; set; }
}
public sealed class RegisterViewModel
{
    [Required, StringLength(120)] public string FullName { get; set; } = "";
    [Required, EmailAddress, StringLength(160)] public string Email { get; set; } = "";
    public CustomerType CustomerType { get; set; } = CustomerType.Local;
    [StringLength(20)] public string? MobileNumber { get; set; }
    [StringLength(40)] public string? PassportNumber { get; set; }
    [StringLength(80)] public string? Nationality { get; set; }
    public string? HomeStreet { get; set; }
    public string? OfficeStreet { get; set; }
    public string? HotelStreet { get; set; }
    public string? HotelName { get; set; }
    public string? RoomNumber { get; set; }
    [Required, MinLength(8), DataType(DataType.Password)] public string Password { get; set; } = "";
    [Required, DataType(DataType.Password), Compare(nameof(Password))] public string ConfirmPassword { get; set; } = "";
    public Language Language { get; set; } = Language.EN;
}
public sealed class CheckoutViewModel
{
    public List<MenuItem> MenuItems { get; set; } = [];
    public List<Address> Addresses { get; set; } = [];
    public List<Hub> Hubs { get; set; } = [];
    public int? SelectedHubId { get; set; }
    public Hub? SelectedHub { get; set; }
    public Hub? QuietHub { get; set; }
    public int QuietHubActiveOrders { get; set; }
    public int ActiveOrders { get; set; }
    public bool IsQuietHub { get; set; }
    public double EstimatedDistanceKm { get; set; }
    public decimal EstimatedDeliveryFee { get; set; }
}
public sealed class ComplaintInput
{
    public int OrderId { get; set; }
    public ComplaintReason Reason { get; set; }
    [Required, StringLength(500)] public string Description { get; set; } = "";
    [Required] public Microsoft.AspNetCore.Http.IFormFile? Photo { get; set; }
}
