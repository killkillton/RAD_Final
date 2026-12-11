using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;

namespace SaigonBite.Web.Repositories;

public interface IRepository<T> where T : class
{
    IQueryable<T> Query { get; }
    Task<T?> FindAsync(int id, CancellationToken ct = default);
    Task AddAsync(T entity, CancellationToken ct = default);
    void Update(T entity);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
public class EfRepository<T>(AppDbContext db) : IRepository<T> where T : class
{
    public IQueryable<T> Query => db.Set<T>();
    public Task<T?> FindAsync(int id, CancellationToken ct = default) => db.Set<T>().FindAsync([id], ct).AsTask();
    public async Task AddAsync(T entity, CancellationToken ct = default) => await db.Set<T>().AddAsync(entity, ct);
    public void Update(T entity) => db.Set<T>().Update(entity);
    public Task<int> SaveChangesAsync(CancellationToken ct = default) => db.SaveChangesAsync(ct);
}
public interface IMenuRepository
{
    Task<List<MenuItem>> GetAvailableAsync(int hubId, CancellationToken ct = default);
    Task<List<Hub>> GetOpenHubsAsync(CancellationToken ct = default);
}
public sealed class MenuRepository(AppDbContext db) : IMenuRepository
{
    public Task<List<MenuItem>> GetAvailableAsync(int hubId, CancellationToken ct = default) => db.MenuItems.Where(item => item.Status == AccountStatus.Active && item.Hubs.Any(link => link.HubId == hubId && link.Availability == Availability.Available)).Include(item => item.Brand).ToListAsync(ct);
    public Task<List<Hub>> GetOpenHubsAsync(CancellationToken ct = default) => db.Hubs.Where(x => x.Status != HubStatus.Closed).ToListAsync(ct);
}
public interface IOrderRepository
{
    Task<Order?> GetForCustomerAsync(int orderId, int customerId, CancellationToken ct = default);
    Task<List<Order>> GetCustomerOrdersAsync(int customerId, CancellationToken ct = default);
}
public sealed class OrderRepository(AppDbContext db) : IOrderRepository
{
    public Task<Order?> GetForCustomerAsync(int orderId, int customerId, CancellationToken ct = default) => db.Orders.Include(x => x.Lines).ThenInclude(x => x.MenuItem).Include(x => x.Payment).SingleOrDefaultAsync(x => x.OrderId == orderId && x.CustomerId == customerId, ct);
    public Task<List<Order>> GetCustomerOrdersAsync(int customerId, CancellationToken ct = default) => db.Orders.Where(x => x.CustomerId == customerId).OrderByDescending(x => x.PlacedAt).ToListAsync(ct);
}
