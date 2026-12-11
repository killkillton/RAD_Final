using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;
using SaigonBite.Web.Services;
using SaigonBite.Web.ViewModels;

namespace SaigonBite.Web.Controllers;
[Authorize(Roles = "Customer")]
public sealed class OrdersController(AppDbContext db, PricingService pricing, OrderStateService states, ComplaintService complaints, PaymentService payments, IWebHostEnvironment environment) : Controller
{
    private int CustomerId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    public async Task<IActionResult> Index(CancellationToken ct) => View(await db.Orders.Where(x => x.CustomerId == CustomerId).Include(x => x.Payment).OrderByDescending(x => x.PlacedAt).ToListAsync(ct));
    [HttpGet] public async Task<IActionResult> Checkout(int? hubId, CancellationToken ct)
    {
        var addresses = await db.Addresses.Where(x => x.CustomerId == CustomerId).ToListAsync(ct);
        var hubs = await db.Hubs.Where(x => x.Status != HubStatus.Closed).OrderBy(x => x.Name).ToListAsync(ct);
        var menu = await db.MenuItems.Where(x => x.Status == AccountStatus.Active && x.Hubs.Any(h => h.Availability == Availability.Available && h.Hub!.Status != HubStatus.Closed)).Include(x => x.Brand).ToListAsync(ct);
        var hub = hubs.FirstOrDefault(x => x.HubId == hubId) ?? hubs.FirstOrDefault();
        var address = addresses.FirstOrDefault();
        var distance = hub is not null && address is not null ? pricing.DistanceKm(hub, address) : 1.2;
        var activeCount = hub is null ? 0 : await db.Orders.CountAsync(x => x.HubId == hub.HubId && x.State != OrderState.Delivered && x.State != OrderState.Cancelled && x.State != OrderState.Rejected && x.State != OrderState.Failed && x.State != OrderState.Refunded, ct);
        Hub? quietHub = null;
        var quietHubActiveOrders = 0;
        foreach (var candidate in hubs.Where(x => x.HubId != hub?.HubId))
        {
            var candidateOrders = await db.Orders.CountAsync(x => x.HubId == candidate.HubId && x.State != OrderState.Delivered && x.State != OrderState.Cancelled && x.State != OrderState.Rejected && x.State != OrderState.Failed && x.State != OrderState.Refunded, ct);
            if (candidateOrders < Math.Max(1, candidate.CapacityThreshold / 2)) { quietHub = candidate; quietHubActiveOrders = candidateOrders; break; }
        }
        return View(new CheckoutViewModel { Addresses = addresses, Hubs = hubs, MenuItems = menu, SelectedHubId = hub?.HubId, SelectedHub = hub, QuietHub = quietHub, QuietHubActiveOrders = quietHubActiveOrders, ActiveOrders = activeCount, IsQuietHub = hub is not null && activeCount < Math.Max(1, hub.CapacityThreshold / 2), EstimatedDistanceKm = distance, EstimatedDeliveryFee = pricing.DeliveryFee(Math.Min(distance, PricingService.MaxDeliveryDistanceKm)) });
    }
    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Checkout(int addressId, int[] itemIds, int[] quantities, PaymentMethod method, string? voucherCode, int? hubId, CancellationToken ct)
    {
        var address = await db.Addresses.SingleOrDefaultAsync(x => x.AddressId == addressId && x.CustomerId == CustomerId, ct);
        if (address is null || itemIds.Length == 0 || itemIds.Length != quantities.Length || quantities.Any(x => x < 1 || x > 20)) return BadRequest("Choose a valid address and item quantities.");
        var wanted = itemIds.Distinct().ToArray();
        if (wanted.Length != itemIds.Length) return BadRequest("Duplicate menu items are not allowed.");
        var hubs = await db.HubMenuItems.Include(x => x.Hub).Include(x => x.MenuItem).Where(x => wanted.Contains(x.MenuItemId) && x.Availability == Availability.Available && x.MenuItem!.Status == AccountStatus.Active && x.Hub!.Status != HubStatus.Closed).ToListAsync(ct);
        var eligible = hubs.GroupBy(x => x.HubId).Where(g => g.Select(x => x.MenuItemId).Distinct().Count() == wanted.Length)
            .Select(g => new { Hub = g.First().Hub!, Rows = g.ToList(), Distance = pricing.DistanceKm(g.First().Hub!.Latitude, g.First().Hub!.Longitude, address.Latitude, address.Longitude) })
            .Where(x => x.Distance <= PricingService.MaxDeliveryDistanceKm).OrderBy(x => x.Distance).ToList();
        if (eligible.Count == 0) return BadRequest("No open hub can fulfill all selected items within 10 km.");
        var chosen = eligible.FirstOrDefault(x => x.Hub.HubId == hubId) ?? eligible[0];
        if (hubId.HasValue && chosen.Hub.HubId != hubId.Value)
            TempData["Notice"] = "Your selected hub could not prepare every item, so we switched to the nearest available hub.";
        var items = chosen.Rows.ToDictionary(x => x.MenuItemId, x => x.MenuItem!);
        var lines = wanted.Select((id, i) => (Item: items[id], Quantity: quantities[Array.IndexOf(itemIds, id)])).ToList();
        Voucher? voucher = null;
        if (!string.IsNullOrWhiteSpace(voucherCode))
        {
            voucher = await db.Vouchers.SingleOrDefaultAsync(x => x.Code.ToUpper() == voucherCode.Trim().ToUpper(), ct);
            if (voucher is null) return BadRequest("Voucher was not found.");
        }
        var activeCount = await db.Orders.CountAsync(x => x.HubId == chosen.Hub.HubId && x.State != OrderState.Delivered && x.State != OrderState.Cancelled && x.State != OrderState.Rejected && x.State != OrderState.Failed && x.State != OrderState.Refunded, ct);
        var quiet = activeCount < Math.Max(1, chosen.Hub.CapacityThreshold / 2);
        PriceQuote quote;
        try { quote = pricing.Quote(lines.Select(x => (x.Item.Price, x.Quantity)), chosen.Distance, quiet, voucher); }
        catch (InvalidOperationException ex) { return BadRequest(ex.Message); }
        await using var tx = await db.Database.BeginTransactionAsync(ct);
        var order = new Order { OrderNo = $"SB-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..20], CustomerId = CustomerId, HubId = chosen.Hub.HubId, AddressId = addressId, VoucherId = voucher?.VoucherId, State = OrderState.Draft, Subtotal = quote.Subtotal, QuietHubDiscount = quote.QuietHubDiscount, VoucherDiscount = quote.VoucherDiscount, DeliveryFee = quote.DeliveryFee, Total = quote.Total, DistanceKm = quote.DistanceKm };
        for (var i = 0; i < lines.Count; i++) order.Lines.Add(new OrderLine { LineNo = i + 1, MenuItemId = lines[i].Item.MenuItemId, Quantity = lines[i].Quantity, UnitPrice = lines[i].Item.Price });
        states.Transition(order, OrderState.Pending);
        var paymentResult = await payments.PayAsync(method, quote.Total, ct);
        if (!paymentResult.Success) return BadRequest(paymentResult.Error);
        var payment = new Payment { Order = order, Method = method, Amount = quote.Total, GatewayRef = paymentResult.Reference, PaidAt = method == PaymentMethod.Cod ? null : DateTime.UtcNow, Status = method == PaymentMethod.Cod ? PaymentStatus.CodPending : PaymentStatus.Paid };
        order.Payment = payment; db.Orders.Add(order); await db.SaveChangesAsync(ct); await tx.CommitAsync(ct);
        return RedirectToAction(nameof(Details), new { id = order.OrderId });
    }

    [HttpGet]
    public async Task<IActionResult> PreviewQuote(int addressId, int[] itemIds, int[] quantities, int hubId, string? voucherCode, CancellationToken ct)
    {
        if (itemIds.Length == 0 || itemIds.Length != quantities.Length || quantities.Any(x => x < 1 || x > 20) || itemIds.Distinct().Count() != itemIds.Length)
            return BadRequest(new { error = "Choose valid items and quantities first." });
        var address = await db.Addresses.SingleOrDefaultAsync(x => x.AddressId == addressId && x.CustomerId == CustomerId, ct);
        var hub = await db.Hubs.SingleOrDefaultAsync(x => x.HubId == hubId && x.Status != HubStatus.Closed, ct);
        if (address is null || hub is null) return BadRequest(new { error = "Choose an available address and hub." });
        var wanted = itemIds.ToHashSet();
        var rows = await db.HubMenuItems.Include(x => x.MenuItem).Where(x => x.HubId == hubId && wanted.Contains(x.MenuItemId) && x.Availability == Availability.Available && x.MenuItem!.Status == AccountStatus.Active).ToListAsync(ct);
        if (rows.Count != wanted.Count) return BadRequest(new { error = "This hub cannot prepare every selected item." });
        var activeCount = await db.Orders.CountAsync(x => x.HubId == hubId && x.State != OrderState.Delivered && x.State != OrderState.Cancelled && x.State != OrderState.Rejected && x.State != OrderState.Failed && x.State != OrderState.Refunded, ct);
        var quiet = activeCount < Math.Max(1, hub.CapacityThreshold / 2);
        Voucher? voucher = null;
        if (!string.IsNullOrWhiteSpace(voucherCode))
        {
            voucher = await db.Vouchers.SingleOrDefaultAsync(x => x.Code.ToUpper() == voucherCode.Trim().ToUpper(), ct);
            if (voucher is null) return BadRequest(new { error = "Voucher was not found." });
        }
        try
        {
            var priceById = rows.ToDictionary(x => x.MenuItemId, x => x.MenuItem!.Price);
            var lines = itemIds.Select((id, index) => (priceById[id], quantities[index]));
            var quote = pricing.Quote(lines, pricing.DistanceKm(hub, address), quiet, voucher);
            return Json(quote);
        }
        catch (InvalidOperationException ex) { return BadRequest(new { error = ex.Message }); }
    }

    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var order = await db.Orders.Include(x => x.Hub).Include(x => x.Lines).ThenInclude(x => x.MenuItem).Include(x => x.Payment).Include(x => x.Address).Include(x => x.Complaint).Include(x => x.Rating).SingleOrDefaultAsync(x => x.OrderId == id && x.CustomerId == CustomerId, ct);
        return order is null ? NotFound() : View(order);
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Cancel(int id, CancellationToken ct)
    {
        var order = await db.Orders.Include(x => x.Payment).SingleOrDefaultAsync(x => x.OrderId == id && x.CustomerId == CustomerId, ct);
        if (order is null) return NotFound();
        try { states.Transition(order, OrderState.Cancelled, reason: "Cancelled by customer."); if (order.Payment is not null) order.Payment.Status = PaymentStatus.Voided; await db.SaveChangesAsync(ct); }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Details), new { id });
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Rate(int id, int foodStars, int deliveryStars, string? comment, CancellationToken ct)
    {
        var order = await db.Orders.SingleOrDefaultAsync(x => x.OrderId == id && x.CustomerId == CustomerId, ct);
        if (order is null) return NotFound();
        if (order.State != OrderState.Delivered || foodStars is < 1 or > 5 || deliveryStars is < 1 or > 5 || await db.Ratings.AnyAsync(x => x.OrderId == id, ct)) return BadRequest("Only delivered orders may receive one rating with 1–5 stars.");
        db.Ratings.Add(new Rating { OrderId = id, CustomerId = CustomerId, FoodStars = foodStars, DeliveryStars = deliveryStars, Comment = comment?.Trim() }); await db.SaveChangesAsync(ct); return RedirectToAction(nameof(Details), new { id });
    }
    [HttpPost, ValidateAntiForgeryToken] public async Task<IActionResult> Complain(ComplaintInput input, CancellationToken ct)
    {
        var order = await db.Orders.Include(x => x.Complaint).SingleOrDefaultAsync(x => x.OrderId == input.OrderId && x.CustomerId == CustomerId, ct);
        if (order is null) return NotFound();
        if (input.Photo is null || input.Photo.Length == 0 || input.Photo.Length > 5 * 1024 * 1024 || !new[] { ".jpg", ".jpeg", ".png", ".webp" }.Contains(Path.GetExtension(input.Photo.FileName).ToLowerInvariant()))
            return BadRequest("Upload a JPG, PNG, or WebP photo under 5 MB.");
        if (!ModelState.IsValid || !complaints.CanSubmit(order, DateTime.UtcNow)) return BadRequest("Complaint must include a valid photo and be submitted within two hours of delivery.");
        var proofDirectory = Path.Combine(environment.WebRootPath, "uploads", "proofs");
        Directory.CreateDirectory(proofDirectory);
        var proofName = $"{Guid.NewGuid():N}{Path.GetExtension(input.Photo.FileName).ToLowerInvariant()}";
        await using (var stream = System.IO.File.Create(Path.Combine(proofDirectory, proofName))) await input.Photo.CopyToAsync(stream, ct);
        db.Complaints.Add(new Complaint { OrderId = order.OrderId, CustomerId = CustomerId, Reason = input.Reason, Description = input.Description.Trim(), PhotoUrl = $"/uploads/proofs/{proofName}" }); await db.SaveChangesAsync(ct); return RedirectToAction(nameof(Details), new { id = order.OrderId });
    }
}
