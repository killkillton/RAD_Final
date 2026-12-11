using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SaigonBite.Web.Data;
using SaigonBite.Web.Domain;
using SaigonBite.Web.Repositories;
using SaigonBite.Web.Services;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
var provider = builder.Configuration["Database:Provider"] ?? "Sqlite";
if (provider.Equals("SqlServer", StringComparison.OrdinalIgnoreCase))
    builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(builder.Configuration.GetConnectionString("SqlServer") ?? "Server=(localdb)\\mssqllocaldb;Database=SaigonBiteDb;Trusted_Connection=True;TrustServerCertificate=True"));
else
    builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlite(builder.Configuration.GetConnectionString("Sqlite") ?? "Data Source=saigonbite.db"));
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme).AddCookie(o => { o.LoginPath = "/Account/Login"; o.AccessDeniedPath = "/Home/AccessDenied"; o.Cookie.Name = "SaigonBite.Auth"; o.SlidingExpiration = true; o.ExpireTimeSpan = TimeSpan.FromHours(8); });
builder.Services.AddAuthorization();
builder.Services.AddScoped<IPasswordHasher<Customer>, PasswordHasher<Customer>>();
builder.Services.AddScoped<IPasswordHasher<StaffAccount>, PasswordHasher<StaffAccount>>();
builder.Services.AddScoped<PricingService>(); builder.Services.AddScoped<OrderStateService>(); builder.Services.AddScoped<ComplaintService>();
builder.Services.AddScoped<HubLoadBalancer>(); builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<IPaymentStrategy>(_ => new SandboxPaymentStrategy(PaymentMethod.MoMo));
builder.Services.AddScoped<IPaymentStrategy>(_ => new SandboxPaymentStrategy(PaymentMethod.VnPay));
builder.Services.AddScoped<IPaymentStrategy>(_ => new SandboxPaymentStrategy(PaymentMethod.Card));
builder.Services.AddScoped<IPaymentStrategy>(_ => new SandboxPaymentStrategy(PaymentMethod.PayPal));
builder.Services.AddScoped<IPaymentStrategy>(_ => new SandboxPaymentStrategy(PaymentMethod.Cod));
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddScoped<IMenuRepository, MenuRepository>(); builder.Services.AddScoped<IOrderRepository, OrderRepository>();
var app = builder.Build();
if (!app.Environment.IsDevelopment()) { app.UseExceptionHandler("/Home/Error"); app.UseHsts(); }
app.UseHttpsRedirection(); app.UseStaticFiles();
app.Use(async (context, next) =>
{
    var language = context.Request.Query["lang"].ToString();
    if (language is "EN" or "VN") context.Response.Cookies.Append("SaigonBite.Lang", language, new CookieOptions { Expires = DateTimeOffset.UtcNow.AddYears(1), IsEssential = true, SameSite = SameSiteMode.Lax });
    await next();
});
app.UseRouting(); app.UseAuthentication(); app.UseAuthorization();
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await DemoDataSeeder.SeedAsync(db, scope.ServiceProvider.GetRequiredService<IPasswordHasher<Customer>>(), scope.ServiceProvider.GetRequiredService<IPasswordHasher<StaffAccount>>());
}
app.Run();
