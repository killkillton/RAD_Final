using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;

namespace SaigonBite.Web.Controllers;
public sealed class MenuController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(int? hubId, int? brandId, CancellationToken ct)
    {
        var hubs = await db.Hubs.OrderBy(x => x.Name).ToListAsync(ct);
        var selected = hubId ?? hubs.FirstOrDefault()?.HubId;
        var brands = await db.Brands.Where(x => x.Status == AccountStatus.Active).OrderBy(x => x.NameEn).ToListAsync(ct);
        ViewBag.Hubs = hubs; ViewBag.SelectedHubId = selected; ViewBag.Brands = brands; ViewBag.SelectedBrandId = brandId;
        if (selected is null) return View(new List<MenuItem>());
        var hub = hubs.Single(x => x.HubId == selected);
        var links = await db.HubMenuItems.Where(x => x.HubId == selected && x.MenuItem!.Status == AccountStatus.Active && x.MenuItem.Brand!.Status == AccountStatus.Active)
            .Include(x => x.MenuItem).ThenInclude(x => x!.Brand).ToListAsync(ct);
        var menu = links.Where(x => brandId is null || x.MenuItem!.BrandId == brandId).Select(x => x.MenuItem!).OrderBy(item => item.Brand!.NameEn).ThenBy(item => item.NameEn).ToList();
        ViewBag.Stock = links.ToDictionary(x => x.MenuItemId, x => x.Availability);
        ViewBag.SelectedHub = hub;
        ViewBag.ActiveOrders = await db.Orders.CountAsync(x => x.HubId == selected && x.State != OrderState.Delivered && x.State != OrderState.Cancelled && x.State != OrderState.Rejected && x.State != OrderState.Failed && x.State != OrderState.Refunded, ct);
        return View(menu);
    }
}
