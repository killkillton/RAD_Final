using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;

namespace SaigonBite.Web.Services;

public static class DemoDataSeeder
{
    public static async Task SeedAsync(AppDbContext db, IPasswordHasher<Customer> customerHasher, IPasswordHasher<StaffAccount> staffHasher)
    {
        await db.Database.EnsureCreatedAsync();

        var hubs = await db.Hubs.OrderBy(x => x.HubId).ToListAsync();
        var benthanh = hubs.FirstOrDefault(x => x.Name.Contains("Bến Thành", StringComparison.OrdinalIgnoreCase));
        if (benthanh is null)
        {
            benthanh = new Hub { Name = "SaigonBite Hub - Bến Thành (D1)", Street = "24 Lê Lai", District = "District 1 · Bến Thành", Latitude = 10.7725, Longitude = 106.6980 };
            db.Hubs.Add(benthanh);
            hubs.Add(benthanh);
        }
        AddHubIfMissing(hubs, db, "SaigonBite Hub - Võ Văn Tần (D3)", "18 Võ Văn Tần", "District 3 · Võ Văn Tần", 10.7805, 106.6910);
        AddHubIfMissing(hubs, db, "SaigonBite Hub - Landmark (Bình Thạnh)", "208 Nguyễn Hữu Cảnh", "Bình Thạnh · Landmark", 10.7950, 106.7218);
        await db.SaveChangesAsync();

        var brands = await db.Brands.ToListAsync();
        var phoBrand = GetOrAddBrand(db, brands, "Saigon Phở House", "Phở Sài Gòn", "Vietnamese Noodle");
        var banhMiBrand = GetOrAddBrand(db, brands, "Bánh Mì Street", "Bánh Mì Phố", "Vietnamese Street Food");
        var greenBrand = GetOrAddBrand(db, brands, "Green Bowl Saigon", "Salad Xanh Sài Gòn", "Fresh & Healthy");

        var customer = await db.Customers.FirstOrDefaultAsync(x => x.Email == "customer@saigonbite.demo");
        if (customer is null)
        {
            var local = new LocalCustomer { FullName = "Nguyễn Minh Anh", Email = "customer@saigonbite.demo", MobileNumber = "0903123456", Language = Language.VN };
            local.PasswordHash = customerHasher.HashPassword(local, "BiteDemo123!");
            customer = local;
            db.Customers.Add(customer);
        }

        await AddStaff(db, staffHasher, "kitchen", "Demo Kitchen", StaffRole.KitchenStaff, benthanh);
        await AddStaff(db, staffHasher, "shipper", "Demo Shipper", StaffRole.Shipper, benthanh);
        await AddStaff(db, staffHasher, "office", "Demo Office", StaffRole.OfficeStaff, null);
        await AddStaff(db, staffHasher, "admin", "Demo Admin", StaffRole.Admin, null);
        await AddStaff(db, staffHasher, "manager", "Demo Manager", StaffRole.Manager, null);

        if (!await db.Addresses.AnyAsync(x => x.CustomerId == customer.CustomerId))
        {
            db.Addresses.AddRange(
                new Address { Customer = customer, Label = AddressType.Home, Street = "45 Lý Tự Trọng", Ward = "Bến Nghé", District = "District 1", Latitude = 10.7760, Longitude = 106.7010 },
                new Address { Customer = customer, Label = AddressType.Office, Street = "12 Nguyễn Huệ", Ward = "Bến Nghé", District = "District 1", Latitude = 10.7732, Longitude = 106.7030 },
                new Address { Customer = customer, Label = AddressType.Hotel, Street = "22-36 Nguyễn Huệ", Ward = "Bến Nghé", District = "District 1", Latitude = 10.7740, Longitude = 106.7035, HotelName = "Riverside Saigon Hotel", RoomNumber = "1208" });
        }

        var menu = await db.MenuItems.ToListAsync();
        var soup = GetOrAddItem(db, menu, phoBrand, "Special Beef Phở", "Phở Bò Đặc Biệt", "Slow-simmered beef broth with brisket and herbs.", "Nước dùng bò hầm cùng nạm và rau thơm.", 85000m);
        var banhMi = GetOrAddItem(db, menu, banhMiBrand, "Saigon Bánh Mì", "Bánh Mì Sài Gòn", "Crispy baguette with savory fillings.", "Bánh mì giòn với nhân đậm đà.", 45000m);
        var salad = GetOrAddItem(db, menu, greenBrand, "Mekong Green Bowl", "Tô Xanh Mekong", "Fresh greens, avocado, herbs and sesame dressing.", "Rau xanh tươi, bơ, rau thơm và sốt mè.", 79000m);
        await db.SaveChangesAsync();

        foreach (var hub in hubs)
        foreach (var item in new[] { soup, banhMi, salad })
            if (!await db.HubMenuItems.AnyAsync(x => x.HubId == hub.HubId && x.MenuItemId == item.MenuItemId))
                db.HubMenuItems.Add(new HubMenuItem { Hub = hub, MenuItem = item, Availability = Availability.Available });

        if (!await db.Vouchers.AnyAsync(x => x.Code == "SAIGON20"))
            db.Vouchers.Add(new Voucher { Code = "SAIGON20", DiscountType = DiscountType.Percentage, DiscountValue = 20, MaxDiscount = 50000, MinSpend = 100000, StartDate = new DateOnly(2026, 1, 1), ExpiryDate = new DateOnly(2027, 12, 31) });
        if (!await db.Vouchers.AnyAsync(x => x.Code == "WELCOME25K"))
            db.Vouchers.Add(new Voucher { Code = "WELCOME25K", DiscountType = DiscountType.FixedAmount, DiscountValue = 25000, MinSpend = 80000, StartDate = new DateOnly(2026, 1, 1), ExpiryDate = new DateOnly(2027, 12, 31) });

        await db.SaveChangesAsync();

        if (!await db.Orders.AnyAsync())
        {
            var address = await db.Addresses.FirstAsync(x => x.CustomerId == customer.CustomerId);
            var shipper = await db.StaffAccounts.SingleAsync(x => x.Username == "shipper");
            var now = DateTime.UtcNow;
            var pending = BuildOrder("SB-20261210-0008", OrderState.Pending, customer, benthanh, address, soup, PaymentMethod.MoMo, PaymentStatus.Paid, now.AddMinutes(-8));
            var preparing = BuildOrder("SB-20261211-0003", OrderState.Preparing, customer, benthanh, address, banhMi, PaymentMethod.VnPay, PaymentStatus.Paid, now.AddMinutes(-22));
            preparing.ConfirmedAt = now.AddMinutes(-20); preparing.PreparingAt = now.AddMinutes(-15);
            var ready = BuildOrder("SB-20261212-0004", OrderState.Ready, customer, benthanh, address, soup, PaymentMethod.Cod, PaymentStatus.CodPending, now.AddMinutes(-35));
            ready.ConfirmedAt = now.AddMinutes(-30); ready.PreparingAt = now.AddMinutes(-25); ready.ReadyAt = now.AddMinutes(-5);
            var delivered = BuildOrder("SB-20261210-0006", OrderState.Delivered, customer, benthanh, address, salad, PaymentMethod.Card, PaymentStatus.Paid, now.AddDays(-1));
            delivered.ConfirmedAt = delivered.PlacedAt!.Value.AddMinutes(2); delivered.PreparingAt = delivered.PlacedAt.Value.AddMinutes(6); delivered.ReadyAt = delivered.PlacedAt.Value.AddMinutes(14); delivered.DeliveredAt = delivered.PlacedAt.Value.AddMinutes(31); delivered.ClosedAt = delivered.DeliveredAt;
            delivered.Deliveries.Add(new Delivery { Shipper = shipper, Status = DeliveryStatus.Completed, AssignedAt = delivered.ReadyAt.Value, PickedUpAt = delivered.ReadyAt.Value.AddMinutes(2), CompletedAt = delivered.DeliveredAt });
            db.Orders.AddRange(pending, preparing, ready, delivered);
            await db.SaveChangesAsync();
        }
    }

    private static void AddHubIfMissing(List<Hub> hubs, AppDbContext db, string name, string street, string district, double latitude, double longitude)
    {
        if (hubs.Any(x => x.Name.Equals(name, StringComparison.OrdinalIgnoreCase))) return;
        var hub = new Hub { Name = name, Street = street, District = district, Latitude = latitude, Longitude = longitude };
        hubs.Add(hub);
        db.Hubs.Add(hub);
    }

    private static Brand GetOrAddBrand(AppDbContext db, List<Brand> brands, string nameEn, string nameVi, string cuisine)
    {
        var brand = brands.FirstOrDefault(x => x.NameEn == nameEn);
        if (brand is not null) return brand;
        brand = new Brand { NameEn = nameEn, NameVi = nameVi, Cuisine = cuisine };
        db.Brands.Add(brand);
        brands.Add(brand);
        return brand;
    }

    private static MenuItem GetOrAddItem(AppDbContext db, List<MenuItem> items, Brand brand, string nameEn, string nameVi, string descriptionEn, string descriptionVi, decimal price)
    {
        var item = items.FirstOrDefault(x => x.NameEn == nameEn);
        if (item is not null) return item;
        item = new MenuItem { Brand = brand, NameEn = nameEn, NameVi = nameVi, DescriptionEn = descriptionEn, DescriptionVi = descriptionVi, Price = price };
        db.MenuItems.Add(item);
        items.Add(item);
        return item;
    }

    private static async Task AddStaff(AppDbContext db, IPasswordHasher<StaffAccount> hasher, string username, string fullName, StaffRole role, Hub? hub)
    {
        if (await db.StaffAccounts.AnyAsync(x => x.Username == username)) return;
        var staff = new StaffAccount { Username = username, FullName = fullName, Role = role, Hub = hub };
        staff.PasswordHash = hasher.HashPassword(staff, "BiteDemo123!");
        db.StaffAccounts.Add(staff);
    }

    private static Order BuildOrder(string orderNo, OrderState state, Customer customer, Hub hub, Address address, MenuItem item, PaymentMethod method, PaymentStatus paymentStatus, DateTime placedAt)
    {
        var subtotal = item.Price;
        const decimal deliveryFee = 15000m;
        return new Order
        {
            OrderNo = orderNo, State = state, Customer = customer, Hub = hub, Address = address, PlacedAt = placedAt,
            Subtotal = subtotal, DeliveryFee = deliveryFee, Total = subtotal + deliveryFee, DistanceKm = 1.2,
            Lines = { new OrderLine { LineNo = 1, MenuItem = item, Quantity = 1, UnitPrice = item.Price } },
            Payment = new Payment { Method = method, Amount = subtotal + deliveryFee, Status = paymentStatus, GatewayRef = $"DEMO-{orderNo}" },
        };
    }
}
