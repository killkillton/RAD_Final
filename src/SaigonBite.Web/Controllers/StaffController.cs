using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;
using SaigonBite.Web.Services;

namespace SaigonBite.Web.Controllers;

[Authorize(Roles = "KitchenStaff,Shipper,OfficeStaff")]
public sealed class StaffController(AppDbContext db, OrderStateService states, ComplaintService complaints) : Controller
{
    private int StaffId => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private int? StaffHubId => int.TryParse(User.FindFirstValue("HubId"), out var hubId) ? hubId : null;

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        if (User.IsInRole(nameof(StaffRole.Shipper))) return RedirectToAction(nameof(Deliveries));
        if (User.IsInRole(nameof(StaffRole.OfficeStaff))) return RedirectToAction(nameof(Complaints));
        if (StaffHubId is not int hubId) return Forbid();
        ViewBag.Hub = await db.Hubs.SingleAsync(x => x.HubId == hubId, ct);
        ViewBag.ActiveOrders = await db.Orders.CountAsync(x => x.HubId == hubId && (x.State == OrderState.Pending || x.State == OrderState.Confirmed || x.State == OrderState.Preparing || x.State == OrderState.Ready), ct);
        var state = Enum.TryParse<OrderState>(Request.Query["state"], out var filter) ? filter : OrderState.Pending;
        ViewBag.SelectedState = state;
        var orders = await db.Orders.Where(x => x.HubId == hubId && x.State == state)
            .Include(x => x.Customer).Include(x => x.Lines).ThenInclude(x => x.MenuItem).OrderBy(x => x.PlacedAt).ToListAsync(ct);
        return View(orders);
    }

    [Authorize(Roles = "KitchenStaff")]
    public async Task<IActionResult> Stock(CancellationToken ct)
    {
        if (StaffHubId is not int hubId) return Forbid();
        ViewBag.Hub = await db.Hubs.SingleAsync(x => x.HubId == hubId, ct);
        var rows = await db.HubMenuItems.Where(x => x.HubId == hubId).Include(x => x.MenuItem).ThenInclude(x => x!.Brand)
            .OrderBy(x => x.MenuItem!.Brand!.NameEn).ThenBy(x => x.MenuItem!.NameEn).ToListAsync(ct);
        return View(rows);
    }

    [Authorize(Roles = "KitchenStaff"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleStock(int menuItemId, CancellationToken ct)
    {
        if (StaffHubId is not int hubId) return Forbid();
        var item = await db.HubMenuItems.SingleOrDefaultAsync(x => x.HubId == hubId && x.MenuItemId == menuItemId, ct);
        if (item is null) return NotFound();
        if (item.Availability == Availability.Available) item.MarkSoldOut(); else item.MarkAvailable();
        await db.SaveChangesAsync(ct);
        TempData["Success"] = "Stock availability updated.";
        return RedirectToAction(nameof(Stock));
    }

    [Authorize(Roles = "OfficeStaff")]
    public async Task<IActionResult> Complaints(ComplaintStatus? status, CancellationToken ct)
    {
        var selected = status ?? ComplaintStatus.Open;
        ViewBag.SelectedStatus = selected;
        var complaints = await db.Complaints.Where(x => x.Status == selected).Include(x => x.Customer).Include(x => x.Order).ThenInclude(x => x!.Hub)
            .Include(x => x.Order).ThenInclude(x => x!.Payment).OrderBy(x => x.SubmittedAt).ToListAsync(ct);
        return View(complaints);
    }

    [Authorize(Roles = "OfficeStaff"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> DecideComplaint(int id, bool approve, string? note, CancellationToken ct)
    {
        var complaint = await db.Complaints.Include(x => x.Order).Include(x => x.Refund).SingleOrDefaultAsync(x => x.ComplaintId == id, ct);
        if (complaint is null) return NotFound();
        if (complaint.Status != ComplaintStatus.Open) return BadRequest("Complaint already decided.");
        var payment = await db.Payments.SingleOrDefaultAsync(x => x.OrderId == complaint.OrderId, ct);
        if (payment is null) return BadRequest("Payment was not found.");
        var reviewer = await db.StaffAccounts.SingleAsync(x => x.StaffId == StaffId, ct);
        if (approve)
        {
            try
            {
                var refund = complaints.Approve(complaint, reviewer, payment, DateTime.UtcNow, note);
                db.Refunds.Add(refund);
                if (complaint.Order is not null) states.Transition(complaint.Order, OrderState.Refunded, reason: "Complaint approved; refunded.");
            }
            catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; return RedirectToAction(nameof(Complaints)); }
        }
        complaint.Status = approve ? ComplaintStatus.Approved : ComplaintStatus.Rejected;
        complaint.DecidedAt = DateTime.UtcNow;
        complaint.DecisionNote = note?.Trim();
        await db.SaveChangesAsync(ct);
        TempData["Success"] = approve ? "Complaint approved and full refund processed." : "Complaint rejected.";
        return RedirectToAction(nameof(Complaints));
    }

    [Authorize(Roles = "KitchenStaff"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Advance(int id, OrderState state, string? reason, CancellationToken ct)
    {
        if (StaffHubId is not int hubId) return Forbid();
        var order = await db.Orders.SingleOrDefaultAsync(x => x.OrderId == id && x.HubId == hubId, ct);
        if (order is null) return NotFound();
        try { states.Transition(order, state, reason: reason); await db.SaveChangesAsync(ct); }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Index), new { state = state == OrderState.Confirmed ? OrderState.Confirmed : state == OrderState.Preparing ? OrderState.Preparing : state == OrderState.Ready ? OrderState.Ready : OrderState.Pending });
    }

    [Authorize(Roles = "Shipper")]
    public async Task<IActionResult> Deliveries(CancellationToken ct)
    {
        var hubId = await db.StaffAccounts.Where(x => x.StaffId == StaffId).Select(x => x.HubId).SingleOrDefaultAsync(ct);
        var ready = await db.Orders.Where(x => x.State == OrderState.Ready && (!hubId.HasValue || x.HubId == hubId))
            .Include(x => x.Hub).Include(x => x.Address).Include(x => x.Deliveries).OrderBy(x => x.ReadyAt).ToListAsync(ct);
        ViewBag.ShipperDeliveries = await db.Deliveries.Where(x => x.ShipperId == StaffId && (x.Status == DeliveryStatus.Assigned || x.Status == DeliveryStatus.PickedUp))
            .Include(x => x.Order).ThenInclude(x => x!.Address).Include(x => x.Order).ThenInclude(x => x!.Hub).OrderByDescending(x => x.AssignedAt).ToListAsync(ct);
        return View(ready);
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Accept(int orderId, CancellationToken ct)
    {
        var hubId = await db.StaffAccounts.Where(x => x.StaffId == StaffId).Select(x => x.HubId).SingleOrDefaultAsync(ct);
        var order = await db.Orders.Include(x => x.Deliveries).SingleOrDefaultAsync(x => x.OrderId == orderId && x.State == OrderState.Ready && (!hubId.HasValue || x.HubId == hubId), ct);
        if (order is null) return NotFound();
        if (order.Deliveries.Any(x => x.Status is DeliveryStatus.Assigned or DeliveryStatus.PickedUp)) { TempData["Error"] = "This delivery is already assigned."; return RedirectToAction(nameof(Deliveries)); }
        db.Deliveries.Add(new Delivery { OrderId = orderId, ShipperId = StaffId });
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Deliveries));
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Release(int id, CancellationToken ct)
    {
        var delivery = await OwnDelivery(id, ct);
        if (delivery is null) return NotFound();
        if (delivery.Status != DeliveryStatus.Assigned) return BadRequest("Only an assigned, not yet picked-up delivery can be released.");
        delivery.Status = DeliveryStatus.Released;
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Deliveries));
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Pickup(int id, CancellationToken ct)
    {
        var delivery = await OwnDelivery(id, ct);
        if (delivery is null) return NotFound();
        if (delivery.Status != DeliveryStatus.Assigned || delivery.Order?.State != OrderState.Ready) return BadRequest("Delivery is not ready for pickup.");
        delivery.Status = DeliveryStatus.PickedUp; delivery.PickedUpAt = DateTime.UtcNow;
        states.Transition(delivery.Order, OrderState.Delivering);
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Deliveries));
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Complete(int id, CancellationToken ct)
    {
        var delivery = await OwnDelivery(id, ct);
        if (delivery?.Order is null) return NotFound();
        if (delivery.Status != DeliveryStatus.PickedUp || delivery.Order.State != OrderState.Delivering) return BadRequest("Pick up the order before completing delivery.");
        states.Transition(delivery.Order, OrderState.Delivered);
        delivery.Status = DeliveryStatus.Completed; delivery.CompletedAt = DateTime.UtcNow;
        if (delivery.Order.Payment?.Method == PaymentMethod.Cod) delivery.Order.Payment.Status = PaymentStatus.Collected;
        if (delivery.Order.Payment?.Method == PaymentMethod.Cod)
            db.CashHandovers.Add(new CashHandover { DeliveryId = delivery.DeliveryId, ShipperId = StaffId, Amount = delivery.Order.Total });
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Handover));
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> FailDelivery(int id, string reason, CancellationToken ct)
    {
        var delivery = await OwnDelivery(id, ct);
        if (delivery?.Order is null) return NotFound();
        if (delivery.Status != DeliveryStatus.PickedUp || string.IsNullOrWhiteSpace(reason)) return BadRequest("A picked-up delivery and failure reason are required.");
        delivery.Status = DeliveryStatus.Failed; delivery.FailureReason = reason.Trim();
        states.Transition(delivery.Order, OrderState.Failed, reason: reason);
        await db.SaveChangesAsync(ct);
        return RedirectToAction(nameof(Deliveries));
    }

    [Authorize(Roles = "Shipper")]
    public async Task<IActionResult> Handover(CancellationToken ct)
    {
        var rows = await db.CashHandovers.Where(x => x.ShipperId == StaffId).Include(x => x.Delivery).ThenInclude(x => x!.Order)
            .OrderByDescending(x => x.CollectedAt).ToListAsync(ct);
        return View(rows);
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> CorrectCash(int id, decimal amount, CancellationToken ct)
    {
        var entry = await db.CashHandovers.SingleOrDefaultAsync(x => x.HandoverId == id && x.ShipperId == StaffId, ct);
        if (entry is null) return NotFound();
        try { entry.Correct(amount); await db.SaveChangesAsync(ct); }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Handover));
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> VoidCash(int id, CancellationToken ct)
    {
        var entry = await db.CashHandovers.SingleOrDefaultAsync(x => x.HandoverId == id && x.ShipperId == StaffId, ct);
        if (entry is null) return NotFound();
        try { entry.Void(); await db.SaveChangesAsync(ct); }
        catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; }
        return RedirectToAction(nameof(Handover));
    }

    [Authorize(Roles = "Shipper"), HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> HandOverCash(CancellationToken ct)
    {
        var rows = await db.CashHandovers.Where(x => x.ShipperId == StaffId && x.Status == CashStatus.Collected).ToListAsync(ct);
        foreach (var row in rows) row.HandOver();
        await db.SaveChangesAsync(ct);
        TempData["Success"] = $"Handed over {rows.Count} cash entr{(rows.Count == 1 ? "y" : "ies")} to the hub.";
        return RedirectToAction(nameof(Handover));
    }

    private Task<Delivery?> OwnDelivery(int id, CancellationToken ct) =>
        db.Deliveries.Include(x => x.Order).ThenInclude(x => x!.Payment).SingleOrDefaultAsync(x => x.DeliveryId == id && x.ShipperId == StaffId, ct);
}
