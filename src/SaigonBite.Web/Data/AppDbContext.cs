using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Domain;

namespace SaigonBite.Web.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Customer> Customers => Set<Customer>();
    public DbSet<LocalCustomer> LocalCustomers => Set<LocalCustomer>();
    public DbSet<ForeignTourist> ForeignTourists => Set<ForeignTourist>();
    public DbSet<Address> Addresses => Set<Address>();
    public DbSet<Hub> Hubs => Set<Hub>();
    public DbSet<StaffAccount> StaffAccounts => Set<StaffAccount>();
    public DbSet<Brand> Brands => Set<Brand>();
    public DbSet<MenuItem> MenuItems => Set<MenuItem>();
    public DbSet<HubMenuItem> HubMenuItems => Set<HubMenuItem>();
    public DbSet<Voucher> Vouchers => Set<Voucher>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderLine> OrderLines => Set<OrderLine>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<Delivery> Deliveries => Set<Delivery>();
    public DbSet<CashHandover> CashHandovers => Set<CashHandover>();
    public DbSet<Rating> Ratings => Set<Rating>();
    public DbSet<Complaint> Complaints => Set<Complaint>();
    public DbSet<Refund> Refunds => Set<Refund>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<Customer>().ToTable("Customers").HasDiscriminator<string>("CustomerType")
            .HasValue<LocalCustomer>("Local").HasValue<ForeignTourist>("Tourist");
        b.Entity<Customer>().HasIndex(x => x.Email).IsUnique();
        b.Entity<Address>().ToTable("Addresses").HasKey(x => x.AddressId); b.Entity<Hub>().ToTable("Hubs").HasKey(x => x.HubId);
        b.Entity<StaffAccount>().ToTable("StaffAccounts").HasKey(x => x.StaffId);
        b.Entity<StaffAccount>().HasIndex(x => x.Username).IsUnique();
        b.Entity<Brand>().ToTable("Brands").HasKey(x => x.BrandId); b.Entity<MenuItem>().ToTable("MenuItems").HasKey(x => x.MenuItemId);
        b.Entity<HubMenuItem>().ToTable("HubMenuItems").HasKey(x => new { x.HubId, x.MenuItemId });
        b.Entity<Voucher>().ToTable("Vouchers").HasKey(x => x.VoucherId);
        b.Entity<Voucher>().HasIndex(x => x.Code).IsUnique();
        b.Entity<Order>().ToTable("Orders").HasKey(x => x.OrderId);
        b.Entity<Order>().HasIndex(x => x.OrderNo).IsUnique();
        b.Entity<OrderLine>().ToTable("OrderLines").HasKey(x => new { x.OrderId, x.LineNo });
        b.Entity<Payment>().ToTable("Payments").HasKey(x => x.PaymentId);
        b.Entity<Payment>().HasIndex(x => x.OrderId).IsUnique();
        b.Entity<Delivery>().ToTable("Deliveries").HasKey(x => x.DeliveryId);
        b.Entity<CashHandover>().ToTable("CashHandovers").HasKey(x => x.HandoverId);
        b.Entity<CashHandover>().HasIndex(x => x.DeliveryId).IsUnique();
        b.Entity<Rating>().ToTable("Ratings").HasKey(x => x.RatingId);
        b.Entity<Rating>().HasIndex(x => x.OrderId).IsUnique();
        b.Entity<Complaint>().ToTable("Complaints").HasKey(x => x.ComplaintId);
        b.Entity<Complaint>().HasIndex(x => x.OrderId).IsUnique();
        b.Entity<Refund>().ToTable("Refunds").HasKey(x => x.RefundId);
        b.Entity<Refund>().HasIndex(x => x.ComplaintId).IsUnique();
        b.Entity<Hub>().Property(x => x.OpenTime).HasConversion<string>();
        b.Entity<Hub>().Property(x => x.CloseTime).HasConversion<string>();
        b.Entity<Voucher>().Property(x => x.StartDate).HasConversion<string>();
        b.Entity<Voucher>().Property(x => x.ExpiryDate).HasConversion<string>();
        foreach (var entity in b.Model.GetEntityTypes())
        foreach (var property in entity.GetProperties())
            if (property.ClrType.IsEnum) property.SetValueConverter((Microsoft.EntityFrameworkCore.Storage.ValueConversion.ValueConverter)Activator.CreateInstance(typeof(Microsoft.EntityFrameworkCore.Storage.ValueConversion.EnumToStringConverter<>).MakeGenericType(property.ClrType))!);
        b.Entity<MenuItem>().Property(x => x.Price).HasPrecision(12, 0);
        b.Entity<Order>().Property(x => x.Subtotal).HasPrecision(12, 0);
        b.Entity<Order>().Property(x => x.QuietHubDiscount).HasPrecision(12, 0);
        b.Entity<Order>().Property(x => x.VoucherDiscount).HasPrecision(12, 0);
        b.Entity<Order>().Property(x => x.DeliveryFee).HasPrecision(12, 0);
        b.Entity<Order>().Property(x => x.Total).HasPrecision(12, 0);
        b.Entity<OrderLine>().Property(x => x.UnitPrice).HasPrecision(12, 0);
        b.Entity<Payment>().Property(x => x.Amount).HasPrecision(12, 0);
        b.Entity<Voucher>().Property(x => x.DiscountValue).HasPrecision(12, 2);
    }
}
