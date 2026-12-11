using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;

namespace SaigonBite.Web.Controllers;
public sealed class HomeController(AppDbContext db) : Controller
{
    public async Task<IActionResult> Index(CancellationToken ct) => View(await db.Brands.Where(x => x.Status == Domain.AccountStatus.Active).Include(x => x.MenuItems).Take(3).ToListAsync(ct));
    public IActionResult AccessDenied() => View();
    public IActionResult Error() => View();
}
