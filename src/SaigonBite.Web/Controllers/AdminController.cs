using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;
using SaigonBite.Web.ViewModels;

namespace SaigonBite.Web.Controllers;

[Authorize(Roles = "Admin")]
public sealed class AdminController(AppDbContext db, IPasswordHasher<Customer> customerHasher, IPasswordHasher<StaffAccount> staffHasher) : Controller
{
    private static readonly string[] Sections = ["hubs", "brands", "menu", "assignments", "vouchers", "staff", "customers"];

    [HttpGet]
    public async Task<IActionResult> Index(string section = "hubs", int? id = null, int? hubId = null, int? menuItemId = null, CancellationToken ct = default)
    {
        section = NormalizeSection(section);
        var input = new AdminRecordInput { Section = section, Id = id, HubId = hubId, MenuItemId = menuItemId };
        if (id.HasValue || (section == "assignments" && hubId.HasValue && menuItemId.HasValue))
            input = await LoadInput(section, id, hubId, menuItemId, ct) ?? input;
        return View(await BuildPage(section, input, ct));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(AdminRecordInput input, CancellationToken ct)
    {
        input.Section = NormalizeSection(input.Section);
        ValidateInput(input);
        if (!ModelState.IsValid)
            return View("Index", await BuildPage(input.Section, input, ct));
        try
        {
            switch (input.Section)
            {
                case "hubs":
                    var hub = input.Id is int hubId ? await db.Hubs.FindAsync([hubId], ct) : new Hub();
                    if (hub is null) return NotFound();
                    hub.Name = input.Name!.Trim(); hub.Street = input.Street!.Trim(); hub.District = input.District!.Trim();
                    hub.Latitude = input.Latitude; hub.Longitude = input.Longitude; hub.CapacityThreshold = input.CapacityThreshold;
                    hub.OpenTime = input.OpenTime; hub.CloseTime = input.CloseTime; hub.Status = input.HubStatus;
                    if (input.Id is null) db.Hubs.Add(hub);
                    break;
                case "brands":
                    var brand = input.Id is int brandId ? await db.Brands.FindAsync([brandId], ct) : new Brand();
                    if (brand is null) return NotFound();
                    brand.NameEn = input.NameEn!.Trim(); brand.NameVi = input.NameVi!.Trim(); brand.Cuisine = input.Cuisine!.Trim(); brand.Status = input.AccountStatus;
                    if (input.Id is null) db.Brands.Add(brand);
                    break;
                case "menu":
                    var item = input.Id is int itemId ? await db.MenuItems.FindAsync([itemId], ct) : new MenuItem();
                    if (item is null) return NotFound();
                    if (!await db.Brands.AnyAsync(x => x.BrandId == input.HubId, ct)) ModelState.AddModelError(nameof(input.HubId), "Select an existing brand.");
                    if (!ModelState.IsValid) return View("Index", await BuildPage(input.Section, input, ct));
                    item.BrandId = input.HubId!.Value; item.NameEn = input.ItemNameEn!.Trim(); item.NameVi = input.ItemNameVi!.Trim();
                    item.DescriptionEn = input.DescriptionEn!.Trim(); item.DescriptionVi = input.DescriptionVi!.Trim(); item.Price = input.Price; item.Status = input.AccountStatus;
                    if (input.Id is null) db.MenuItems.Add(item);
                    break;
                case "assignments":
                    if (!await db.Hubs.AnyAsync(x => x.HubId == input.HubId, ct) || !await db.MenuItems.AnyAsync(x => x.MenuItemId == input.MenuItemId, ct))
                    { ModelState.AddModelError("", "Select an existing hub and menu item."); return View("Index", await BuildPage(input.Section, input, ct)); }
                    var assignment = await db.HubMenuItems.FindAsync([input.HubId!.Value, input.MenuItemId!.Value], ct);
                    if (assignment is null) db.HubMenuItems.Add(new HubMenuItem { HubId = input.HubId.Value, MenuItemId = input.MenuItemId.Value, Availability = input.Availability });
                    else { assignment.Availability = input.Availability; assignment.UpdatedAt = DateTime.UtcNow; }
                    break;
                case "vouchers":
                    var voucher = input.Id is int voucherId ? await db.Vouchers.FindAsync([voucherId], ct) : new Voucher();
                    if (voucher is null) return NotFound();
                    voucher.Code = input.Code!.Trim().ToUpperInvariant(); voucher.DiscountType = input.DiscountType; voucher.DiscountValue = input.DiscountValue;
                    voucher.MaxDiscount = input.MaxDiscount; voucher.MinSpend = input.MinSpend; voucher.StartDate = input.StartDate; voucher.ExpiryDate = input.ExpiryDate; voucher.Status = input.VoucherStatus;
                    if (input.Id is null) db.Vouchers.Add(voucher);
                    break;
                case "staff":
                    var staff = input.Id is int staffId ? await db.StaffAccounts.FindAsync([staffId], ct) : new StaffAccount();
                    if (staff is null) return NotFound();
                    staff.FullName = input.FullName!.Trim(); staff.Username = input.Username!.Trim(); staff.Role = input.Role; staff.HubId = input.StaffHubId; staff.Status = input.AccountStatus;
                    if (!string.IsNullOrWhiteSpace(input.Password)) staff.PasswordHash = staffHasher.HashPassword(staff, input.Password);
                    if (input.Id is null)
                    {
                        if (string.IsNullOrWhiteSpace(input.Password)) ModelState.AddModelError(nameof(input.Password), "Password is required for a new staff account.");
                        if (!ModelState.IsValid) return View("Index", await BuildPage(input.Section, input, ct));
                        db.StaffAccounts.Add(staff);
                    }
                    break;
                case "customers":
                    Customer? customer = input.Id is int customerId ? await db.Customers.SingleOrDefaultAsync(x => x.CustomerId == customerId, ct) : null;
                    if (input.Id.HasValue && customer is null) return NotFound();
                    if (customer is null) customer = input.CustomerType == CustomerType.Tourist ? new ForeignTourist() : new LocalCustomer();
                    customer.FullName = input.FullName!.Trim(); customer.Email = input.Email!.Trim(); customer.Language = input.Language; customer.Status = input.AccountStatus;
                    if (customer is LocalCustomer local) local.MobileNumber = input.MobileNumber?.Trim() ?? "";
                    if (customer is ForeignTourist tourist) { tourist.PassportNumber = input.PassportNumber?.Trim() ?? ""; tourist.Nationality = input.Nationality?.Trim() ?? ""; }
                    if (!string.IsNullOrWhiteSpace(input.Password)) customer.PasswordHash = customerHasher.HashPassword(customer, input.Password);
                    if (input.Id is null)
                    {
                        if (string.IsNullOrWhiteSpace(input.Password)) ModelState.AddModelError(nameof(input.Password), "Password is required for a new customer.");
                        if (customer is LocalCustomer && string.IsNullOrWhiteSpace(input.MobileNumber)) ModelState.AddModelError(nameof(input.MobileNumber), "Mobile number is required.");
                        if (customer is ForeignTourist && (string.IsNullOrWhiteSpace(input.PassportNumber) || string.IsNullOrWhiteSpace(input.Nationality))) ModelState.AddModelError("", "Passport number and nationality are required for a tourist.");
                        if (!ModelState.IsValid) return View("Index", await BuildPage(input.Section, input, ct));
                        db.Customers.Add(customer);
                    }
                    break;
            }
            await db.SaveChangesAsync(ct);
            TempData["AdminMessage"] = "Changes saved.";
            return RedirectToAction(nameof(Index), new { section = input.Section });
        }
        catch (DbUpdateException)
        {
            ModelState.AddModelError("", "The record could not be saved. Check for duplicate values or related records.");
            return View("Index", await BuildPage(input.Section, input, ct));
        }
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string section, int id, int? hubId, int? menuItemId, CancellationToken ct)
    {
        section = NormalizeSection(section);
        try
        {
            switch (section)
            {
                case "hubs": var hub = await db.Hubs.FindAsync([id], ct); if (hub is null) return NotFound(); db.Hubs.Remove(hub); break;
                case "brands": var brand = await db.Brands.FindAsync([id], ct); if (brand is null) return NotFound(); db.Brands.Remove(brand); break;
                case "menu": var item = await db.MenuItems.FindAsync([id], ct); if (item is null) return NotFound(); db.MenuItems.Remove(item); break;
                case "assignments": var assignment = await db.HubMenuItems.FindAsync([hubId ?? 0, menuItemId ?? id], ct); if (assignment is null) return NotFound(); db.HubMenuItems.Remove(assignment); break;
                case "vouchers": var voucher = await db.Vouchers.FindAsync([id], ct); if (voucher is null) return NotFound(); db.Vouchers.Remove(voucher); break;
                case "staff": var staff = await db.StaffAccounts.FindAsync([id], ct); if (staff is null) return NotFound(); db.StaffAccounts.Remove(staff); break;
                case "customers": var customer = await db.Customers.SingleOrDefaultAsync(x => x.CustomerId == id, ct); if (customer is null) return NotFound(); db.Customers.Remove(customer); break;
            }
            await db.SaveChangesAsync(ct);
            TempData["AdminMessage"] = "Record removed.";
        }
        catch (DbUpdateException) { TempData["Error"] = "This record is referenced by other data and cannot be deleted."; }
        return RedirectToAction(nameof(Index), new { section });
    }

    private async Task<AdminMasterViewModel> BuildPage(string section, AdminRecordInput input, CancellationToken ct)
    {
        var hubs = await db.Hubs.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);
        var brands = await db.Brands.AsNoTracking().OrderBy(x => x.NameEn).ToListAsync(ct);
        var items = await db.MenuItems.AsNoTracking().Include(x => x.Brand).OrderBy(x => x.NameEn).ToListAsync(ct);
        var rows = section switch
        {
            "hubs" => await db.Hubs.AsNoTracking().OrderBy(x => x.Name).Select(x => new AdminRecordRow { Id = x.HubId, Title = x.Name, Detail = $"{x.District} · {x.Street} · Capacity {x.CapacityThreshold} · {x.OpenTime}-{x.CloseTime}", Status = x.Status.ToString() }).ToListAsync(ct),
            "brands" => await db.Brands.AsNoTracking().OrderBy(x => x.NameEn).Select(x => new AdminRecordRow { Id = x.BrandId, Title = x.NameEn, Detail = $"{x.NameVi} · {x.Cuisine}", Status = x.Status.ToString() }).ToListAsync(ct),
            "menu" => await db.MenuItems.AsNoTracking().Include(x => x.Brand).OrderBy(x => x.NameEn).Select(x => new AdminRecordRow { Id = x.MenuItemId, Title = x.NameEn, Detail = $"{x.Brand!.NameEn} · {x.Price:N0} VND", Status = x.Status.ToString() }).ToListAsync(ct),
            "assignments" => await db.HubMenuItems.AsNoTracking().Include(x => x.Hub).Include(x => x.MenuItem).OrderBy(x => x.Hub!.Name).Select(x => new AdminRecordRow { Id = x.MenuItemId, HubId = x.HubId, MenuItemId = x.MenuItemId, Title = x.Hub!.Name, Detail = x.MenuItem!.NameEn, Status = x.Availability.ToString() }).ToListAsync(ct),
            "vouchers" => await db.Vouchers.AsNoTracking().OrderBy(x => x.Code).Select(x => new AdminRecordRow { Id = x.VoucherId, Title = x.Code, Detail = $"{x.DiscountType} · {x.DiscountValue:N0}", Status = x.Status.ToString() }).ToListAsync(ct),
            "staff" => await db.StaffAccounts.AsNoTracking().Include(x => x.Hub).OrderBy(x => x.FullName).Select(x => new AdminRecordRow { Id = x.StaffId, Title = x.FullName, Detail = $"{x.Username} · {x.Role} · {(x.Hub == null ? "No hub" : x.Hub.Name)}", Status = x.Status.ToString() }).ToListAsync(ct),
            _ => await db.Customers.AsNoTracking().OrderBy(x => x.FullName).Select(x => new AdminRecordRow { Id = x.CustomerId, Title = x.FullName, Detail = x.Email, Status = x.Status.ToString() }).ToListAsync(ct)
        };
        return new AdminMasterViewModel { Section = section, SectionTitle = SectionTitle(section), Rows = rows, Input = input, Hubs = hubs, Brands = brands, MenuItems = items };
    }

    private async Task<AdminRecordInput?> LoadInput(string section, int? id, int? hubId, int? menuItemId, CancellationToken ct)
    {
        switch (section)
        {
            case "hubs": var h = await db.Hubs.FindAsync([id!.Value], ct); return h is null ? null : new() { Section = section, Id = h.HubId, Name = h.Name, Street = h.Street, District = h.District, Latitude = h.Latitude, Longitude = h.Longitude, CapacityThreshold = h.CapacityThreshold, OpenTime = h.OpenTime, CloseTime = h.CloseTime, HubStatus = h.Status };
            case "brands": var b = await db.Brands.FindAsync([id!.Value], ct); return b is null ? null : new() { Section = section, Id = b.BrandId, NameEn = b.NameEn, NameVi = b.NameVi, Cuisine = b.Cuisine, AccountStatus = b.Status };
            case "menu": var m = await db.MenuItems.FindAsync([id!.Value], ct); return m is null ? null : new() { Section = section, Id = m.MenuItemId, HubId = m.BrandId, ItemNameEn = m.NameEn, ItemNameVi = m.NameVi, DescriptionEn = m.DescriptionEn, DescriptionVi = m.DescriptionVi, Price = m.Price, AccountStatus = m.Status };
            case "assignments": var a = await db.HubMenuItems.FindAsync([hubId!.Value, menuItemId!.Value], ct); return a is null ? null : new() { Section = section, HubId = a.HubId, MenuItemId = a.MenuItemId, Availability = a.Availability };
            case "vouchers": var v = await db.Vouchers.FindAsync([id!.Value], ct); return v is null ? null : new() { Section = section, Id = v.VoucherId, Code = v.Code, DiscountType = v.DiscountType, DiscountValue = v.DiscountValue, MaxDiscount = v.MaxDiscount, MinSpend = v.MinSpend, StartDate = v.StartDate, ExpiryDate = v.ExpiryDate, VoucherStatus = v.Status };
            case "staff": var s = await db.StaffAccounts.FindAsync([id!.Value], ct); return s is null ? null : new() { Section = section, Id = s.StaffId, FullName = s.FullName, Username = s.Username, Role = s.Role, StaffHubId = s.HubId, AccountStatus = s.Status };
            case "customers":
                var c = await db.Customers.SingleOrDefaultAsync(x => x.CustomerId == id, ct);
                if (c is LocalCustomer lc) return new() { Section = section, Id = lc.CustomerId, FullName = lc.FullName, Email = lc.Email, Language = lc.Language, AccountStatus = lc.Status, CustomerType = CustomerType.Local, MobileNumber = lc.MobileNumber };
                if (c is ForeignTourist ft) return new() { Section = section, Id = ft.CustomerId, FullName = ft.FullName, Email = ft.Email, Language = ft.Language, AccountStatus = ft.Status, CustomerType = CustomerType.Tourist, PassportNumber = ft.PassportNumber, Nationality = ft.Nationality };
                return null;
            default: return null;
        }
    }

    private void ValidateInput(AdminRecordInput x)
    {
        var required = new Dictionary<string, string[]>
        {
            ["hubs"] = [x.Name ?? "", x.Street ?? "", x.District ?? ""],
            ["brands"] = [x.NameEn ?? "", x.NameVi ?? "", x.Cuisine ?? ""],
            ["menu"] = [x.ItemNameEn ?? "", x.ItemNameVi ?? "", x.DescriptionEn ?? "", x.DescriptionVi ?? ""],
            ["vouchers"] = [x.Code ?? ""],
            ["staff"] = [x.FullName ?? "", x.Username ?? ""],
            ["customers"] = [x.FullName ?? "", x.Email ?? ""]
        };
        if (required.TryGetValue(x.Section, out var fields) && fields.Any(string.IsNullOrWhiteSpace))
            ModelState.AddModelError("", "Complete all required fields before saving.");
        if (x.Section == "hubs" && x.CloseTime <= x.OpenTime) ModelState.AddModelError(nameof(x.CloseTime), "Closing time must be after opening time.");
        if (x.Section == "vouchers" && x.ExpiryDate < x.StartDate) ModelState.AddModelError(nameof(x.ExpiryDate), "Expiry date must be on or after the start date.");
        if (x.Section == "vouchers" && x.DiscountType == DiscountType.Percentage && x.DiscountValue > 100) ModelState.AddModelError(nameof(x.DiscountValue), "Percentage discounts cannot exceed 100%.");
        if (x.Section == "menu" && x.HubId is null) ModelState.AddModelError(nameof(x.HubId), "Select a brand.");
        if (x.Section == "assignments" && (x.HubId is null || x.MenuItemId is null)) ModelState.AddModelError("", "Select a hub and menu item.");
    }

    private static string NormalizeSection(string? section) => Sections.Contains(section ?? "", StringComparer.OrdinalIgnoreCase) ? section!.ToLowerInvariant() : "hubs";
    private static string SectionTitle(string section) => section switch { "menu" => "Menu items", "assignments" => "Hub assignment", "staff" => "Staff", "customers" => "Customers", "vouchers" => "Vouchers", "brands" => "Brands", _ => "Hubs" };
}
