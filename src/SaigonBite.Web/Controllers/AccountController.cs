using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;
using SaigonBite.Web.ViewModels;

namespace SaigonBite.Web.Controllers;
public sealed class AccountController(AppDbContext db, IPasswordHasher<Customer> customerHasher, IPasswordHasher<StaffAccount> staffHasher) : Controller
{
    [AllowAnonymous, HttpGet] public IActionResult Login(string? returnUrl = null) => View(new LoginViewModel { ReturnUrl = returnUrl });
    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        var identifier = model.UserName.Trim();
        Customer? customer = await db.Customers.SingleOrDefaultAsync(x => x.Email == identifier && x.Status == AccountStatus.Active, ct);
        customer ??= await db.LocalCustomers.SingleOrDefaultAsync(x => x.MobileNumber == identifier && x.Status == AccountStatus.Active, ct);
        if (customer is not null && customerHasher.VerifyHashedPassword(customer, customer.PasswordHash, model.Password) != PasswordVerificationResult.Failed)
        {
            await SignIn(customer.CustomerId.ToString(), customer.FullName, "Customer", customer.Language.ToString());
            return RedirectToLocal(model.ReturnUrl);
        }
        var staff = await db.StaffAccounts.SingleOrDefaultAsync(x => x.Username == identifier && x.Status == AccountStatus.Active, ct);
        if (staff is not null && staffHasher.VerifyHashedPassword(staff, staff.PasswordHash, model.Password) != PasswordVerificationResult.Failed)
        {
            await SignIn(staff.StaffId.ToString(), staff.FullName, staff.Role.ToString(), staff.HubId?.ToString() ?? "");
            return RedirectToLocal(model.ReturnUrl);
        }
        ModelState.AddModelError(string.Empty, "Invalid login credentials."); return View(model);
    }
    [AllowAnonymous, HttpGet] public IActionResult Register() => View(new RegisterViewModel());
    [AllowAnonymous, HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model, CancellationToken ct)
    {
        if (!ModelState.IsValid) return View(model);
        if (model.CustomerType == CustomerType.Local && string.IsNullOrWhiteSpace(model.MobileNumber))
            ModelState.AddModelError(nameof(model.MobileNumber), "A mobile number is required for local customers.");
        if (model.CustomerType == CustomerType.Tourist && (string.IsNullOrWhiteSpace(model.PassportNumber) || string.IsNullOrWhiteSpace(model.Nationality)))
            ModelState.AddModelError(nameof(model.PassportNumber), "Passport number and nationality are required for foreign tourists.");
        if (!ModelState.IsValid) return View(model);
        var email = model.Email.Trim().ToLowerInvariant();
        if (await db.Customers.AnyAsync(x => x.Email == email, ct)) { ModelState.AddModelError(nameof(model.Email), "Email is already registered."); return View(model); }
        Customer customer = model.CustomerType == CustomerType.Tourist
            ? new ForeignTourist { PassportNumber = model.PassportNumber!.Trim(), Nationality = model.Nationality!.Trim() }
            : new LocalCustomer { MobileNumber = model.MobileNumber!.Trim() };
        customer.FullName = model.FullName.Trim(); customer.Email = email; customer.Language = model.Language; customer.Status = AccountStatus.Active;
        customer.PasswordHash = customerHasher.HashPassword(customer, model.Password);
        db.Customers.Add(customer); await db.SaveChangesAsync(ct);
        AddAddress(customer, AddressType.Home, model.HomeStreet);
        AddAddress(customer, AddressType.Office, model.OfficeStreet);
        AddAddress(customer, AddressType.Hotel, model.HotelStreet, model.HotelName, model.RoomNumber);
        await db.SaveChangesAsync(ct);
        await SignIn(customer.CustomerId.ToString(), customer.FullName, "Customer", customer.Language.ToString());
        return RedirectToAction("Index", "Menu");
    }
    [Authorize, HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Logout() { await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme); return RedirectToAction("Index", "Home"); }
    private async Task SignIn(string id, string name, string role, string extra)
    {
        var claims = new List<Claim> { new(ClaimTypes.NameIdentifier, id), new(ClaimTypes.Name, name), new(ClaimTypes.Role, role) };
        if (role == "Customer") claims.Add(new Claim("Language", extra)); else if (int.TryParse(extra, out var hubId)) claims.Add(new Claim("HubId", hubId.ToString()));
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme)));
    }
    private IActionResult RedirectToLocal(string? url) => !string.IsNullOrEmpty(url) && Url.IsLocalUrl(url) ? Redirect(url) : RedirectToAction("Index", "Menu");
    private void AddAddress(Customer customer, AddressType label, string? street, string? hotelName = null, string? roomNumber = null)
    {
        if (string.IsNullOrWhiteSpace(street)) return;
        db.Addresses.Add(new Address { Customer = customer, Label = label, Street = street.Trim(), Ward = "Bến Nghé", District = "District 1", Latitude = 10.7760, Longitude = 106.7010, HotelName = label == AddressType.Hotel ? hotelName?.Trim() : null, RoomNumber = label == AddressType.Hotel ? roomNumber?.Trim() : null });
    }
}
