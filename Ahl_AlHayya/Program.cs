using Ahl_AlHayya.Data;
using Ahl_AlHayya.Repositories.Interfaces;
using Ahl_AlHayya.Repositories.Implementations;
using Ahl_AlHayya.Services.Interfaces;
using Ahl_AlHayya.Services.Implementations;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ── MVC ──────────────────────────────────────────────────────────────────────
builder.Services.AddControllersWithViews();

// ── Database ─────────────────────────────────────────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// ── Session ──────────────────────────────────────────────────────────────────
builder.Services.AddSession(options =>
{
    options.IdleTimeout        = TimeSpan.FromHours(8);
    options.Cookie.HttpOnly    = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.SameAsRequest;
});
builder.Services.AddHttpContextAccessor();

// ── Authentication Repositories & Services ───────────────────────────────────
builder.Services.AddScoped<IAuthRepository, AuthRepository>();
builder.Services.AddScoped<IAuthService,    AuthService>();

// ── Dashboard Repositories & Services ────────────────────────────────────────
builder.Services.AddScoped<IDashboardRepository, DashboardRepository>();
builder.Services.AddScoped<IDashboardService,    DashboardService>();

// ── Profile Repositories & Services ──────────────────────────────────────────
builder.Services.AddScoped<IProfileRepository, ProfileRepository>();
builder.Services.AddScoped<IProfileService,    ProfileService>();

// ── Balance Repositories & Services ──────────────────────────────────────────
builder.Services.AddScoped<IBalanceRepository, BalanceRepository>();
builder.Services.AddScoped<IBalanceService,    BalanceService>();

// ── Notification Repositories & Services ──────────────────────────────────────
builder.Services.AddScoped<INotificationRepository, NotificationRepository>();
builder.Services.AddScoped<INotificationService,    NotificationService>();

// ── Vehicle Repositories & Services ───────────────────────────────────────────
builder.Services.AddScoped<IVehicleRepository, VehicleRepository>();
builder.Services.AddScoped<IVehicleService,    VehicleService>();

// ── Fine Repositories & Services ──────────────────────────────────────────────
builder.Services.AddScoped<IFineRepository, FineRepository>();
builder.Services.AddScoped<IFineService,    FineService>();

// ── Rating Repositories & Services ────────────────────────────────────────────
builder.Services.AddScoped<IRatingRepository, RatingRepository>();
builder.Services.AddScoped<IRatingService,    RatingService>();

// ── Passenger Repositories & Services ─────────────────────────────────────────
builder.Services.AddScoped<IPassengerRepository, PassengerRepository>();
builder.Services.AddScoped<IPassengerService,    PassengerService>();

// ─────────────────────────────────────────────────────────────────────────────
var app = builder.Build();

// ── Pipeline ─────────────────────────────────────────────────────────────────
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseSession();       // must come before UseAuthorization
app.UseAuthorization();

// Default route → Login page
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Auth}/{action=Login}/{id?}");

app.Run();
