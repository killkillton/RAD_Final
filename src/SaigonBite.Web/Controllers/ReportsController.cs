using System.Globalization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;
using SaigonBite.Web.ViewModels;

namespace SaigonBite.Web.Controllers;

[Authorize(Roles = "Manager")]
public sealed class ReportsController(AppDbContext db) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(DateOnly? from, DateOnly? to, int? hubId, int? brandId, ReportType reportType = ReportType.Sales, CancellationToken ct = default)
        => View(await BuildReport(from, to, hubId, brandId, reportType, ct));

    [HttpGet]
    public async Task<IActionResult> ExportCsv(DateOnly? from, DateOnly? to, int? hubId, int? brandId, ReportType reportType = ReportType.Sales, CancellationToken ct = default)
    {
        var report = await BuildReport(from, to, hubId, brandId, reportType, ct);
        var lines = new List<string>
        {
            "Metric,Value",
            $"From,{report.From:yyyy-MM-dd}",
            $"To,{report.To:yyyy-MM-dd}",
            $"Orders,{report.Orders}",
            $"Delivered,{report.Delivered}",
            $"Revenue VND,{report.Revenue.ToString(CultureInfo.InvariantCulture)}",
            $"Average delivery minutes,{report.AverageDeliveryMinutes.ToString(CultureInfo.InvariantCulture)}",
            $"Active hub utilization percent,{report.ActiveHubUtilization.ToString(CultureInfo.InvariantCulture)}",
            $"Failure rate percent,{report.FailureRate.ToString(CultureInfo.InvariantCulture)}",
            "",
            "Hub,Orders,Delivered,Revenue VND,Average order VND"
        };
        lines.AddRange(report.HubRows.Select(x => string.Join(",", Csv(x.HubName), x.Orders, x.Delivered, x.Revenue.ToString(CultureInfo.InvariantCulture), x.AverageOrder.ToString(CultureInfo.InvariantCulture))));
        return File(System.Text.Encoding.UTF8.GetPreamble().Concat(System.Text.Encoding.UTF8.GetBytes(string.Join(Environment.NewLine, lines))).ToArray(), "text/csv; charset=utf-8", $"saigonbite-report-{report.From:yyyyMMdd}-{report.To:yyyyMMdd}.csv");
    }

    [HttpGet]
    public async Task<IActionResult> Print(DateOnly? from, DateOnly? to, int? hubId, int? brandId, ReportType reportType = ReportType.Sales, CancellationToken ct = default)
    {
        ViewData["PrintMode"] = true;
        return View("Index", await BuildReport(from, to, hubId, brandId, reportType, ct));
    }

    private async Task<ManagerReportViewModel> BuildReport(DateOnly? from, DateOnly? to, int? hubId, int? brandId, ReportType reportType, CancellationToken ct)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var rangeTo = to ?? today;
        var rangeFrom = from ?? rangeTo.AddDays(-29);
        if (rangeFrom > rangeTo) (rangeFrom, rangeTo) = (rangeTo, rangeFrom);
        if (rangeTo.DayNumber - rangeFrom.DayNumber > 365) rangeFrom = rangeTo.AddDays(-365);
        var hubs = await db.Hubs.AsNoTracking().OrderBy(x => x.Name).ToListAsync(ct);
        var brands = await db.Brands.AsNoTracking().Where(x => x.Status == AccountStatus.Active).OrderBy(x => x.NameEn).ToListAsync(ct);
        if (hubId.HasValue && !hubs.Any(x => x.HubId == hubId.Value)) hubId = null;
        if (brandId.HasValue && !brands.Any(x => x.BrandId == brandId.Value)) brandId = null;
        var start = rangeFrom.ToDateTime(TimeOnly.MinValue);
        var end = rangeTo.AddDays(1).ToDateTime(TimeOnly.MinValue);
        var orders = db.Orders.AsNoTracking().Include(x => x.Hub).Include(x => x.Payment).Include(x => x.Lines).ThenInclude(x => x.MenuItem)
            .Where(x => x.PlacedAt >= start && x.PlacedAt < end);
        if (hubId.HasValue) orders = orders.Where(x => x.HubId == hubId.Value);
        if (brandId.HasValue) orders = orders.Where(x => x.Lines.Any(line => line.MenuItem != null && line.MenuItem.BrandId == brandId.Value));
        var materialized = await orders.ToListAsync(ct);
        var delivered = materialized.Count(x => x.State == OrderState.Delivered);
        var revenue = materialized.Where(x => x.State == OrderState.Delivered).Sum(x => x.Total);
        var grouped = materialized.GroupBy(x => x.Hub?.Name ?? "Unknown hub").Select(g =>
        {
            var completed = g.Where(x => x.State == OrderState.Delivered).ToList();
            var sum = completed.Sum(x => x.Total);
            return new ReportHubRow { HubName = g.Key, Orders = g.Count(), Delivered = completed.Count, Revenue = sum, AverageOrder = completed.Count == 0 ? 0 : sum / completed.Count };
        }).OrderByDescending(x => x.Revenue).ThenBy(x => x.HubName).ToList();
        var orderIds = materialized.Select(x => x.OrderId).ToArray();
        var deliveries = await db.Deliveries.AsNoTracking().Where(x => orderIds.Contains(x.OrderId)).ToListAsync(ct);
        var completedDeliveries = deliveries.Where(x => x.Status == DeliveryStatus.Completed && x.PickedUpAt.HasValue && x.CompletedAt.HasValue).ToList();
        var averageDelivery = completedDeliveries.Count == 0 ? 0 : (decimal)completedDeliveries.Average(x => (x.CompletedAt!.Value - x.PickedUpAt!.Value).TotalMinutes);
        var failureRate = deliveries.Count == 0 ? 0 : (decimal)deliveries.Count(x => x.Status == DeliveryStatus.Failed) / deliveries.Count * 100;
        var days = Enumerable.Range(0, rangeTo.DayNumber - rangeFrom.DayNumber + 1).Select(offset =>
        {
            var day = rangeFrom.AddDays(offset);
            var dayOrders = materialized.Where(x => x.PlacedAt.HasValue && DateOnly.FromDateTime(x.PlacedAt.Value) == day).ToList();
            var dayDeliveries = deliveries.Where(x => DateOnly.FromDateTime((x.CompletedAt ?? x.AssignedAt).Date) == day).ToList();
            var completedForDay = dayDeliveries.Where(x => x.Status == DeliveryStatus.Completed && x.PickedUpAt.HasValue && x.CompletedAt.HasValue).ToList();
            return new ReportDayPoint
            {
                Day = day, Orders = dayOrders.Count, Revenue = dayOrders.Where(x => x.State == OrderState.Delivered).Sum(x => x.Total),
                Deliveries = dayDeliveries.Count, Failures = dayDeliveries.Count(x => x.Status == DeliveryStatus.Failed),
                AverageDeliveryMinutes = completedForDay.Count == 0 ? 0 : decimal.Round((decimal)completedForDay.Average(x => (x.CompletedAt!.Value - x.PickedUpAt!.Value).TotalMinutes), 1)
            };
        }).ToList();
        var relevantHubs = hubs.Where(x => !hubId.HasValue || x.HubId == hubId.Value).ToList();
        var capacity = relevantHubs.Sum(x => x.CapacityThreshold);
        var activeCount = capacity == 0 ? 0 : await db.Orders.CountAsync(x => relevantHubs.Select(h => h.HubId).Contains(x.HubId) && (x.State == OrderState.Pending || x.State == OrderState.Confirmed || x.State == OrderState.Preparing || x.State == OrderState.Ready || x.State == OrderState.Delivering), ct);
        return new ManagerReportViewModel
        {
            ReportType = reportType, From = rangeFrom, To = rangeTo, HubId = hubId, BrandId = brandId, Hubs = hubs, Brands = brands, Orders = materialized.Count, Delivered = delivered,
            Revenue = revenue, AverageOrder = delivered == 0 ? 0 : revenue / delivered,
            DeliveryRate = materialized.Count == 0 ? 0 : (decimal)delivered / materialized.Count * 100,
            ActiveHubUtilization = capacity == 0 ? 0 : (decimal)activeCount / capacity * 100,
            AverageDeliveryMinutes = decimal.Round(averageDelivery, 1),
            FailureRate = decimal.Round(failureRate, 1),
            HubRows = grouped, Days = days,
            StateBreakdown = materialized.GroupBy(x => x.State).OrderByDescending(g => g.Count()).Select(g => (g.Key.ToString(), g.Count())).ToList(),
            PaymentBreakdown = materialized.GroupBy(x => x.Payment?.Method.ToString() ?? "Unpaid").OrderByDescending(g => g.Count()).Select(g => (g.Key, g.Count())).ToList()
        };
    }

    private static string Csv(string value) => $"\"{value.Replace("\"", "\"\"")}\"";
}
