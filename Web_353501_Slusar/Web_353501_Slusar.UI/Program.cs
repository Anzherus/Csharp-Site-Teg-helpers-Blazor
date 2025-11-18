using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Serilog;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Data;
using Web_353501_Slusar.UI.Models;
using Web_353501_Slusar.UI.HelperClasses;
using Web_353501_Slusar.UI.Services.Cart;
using Web_353501_Slusar.UI.Middleware;
using CartEntity = Web_353501_Slusar.Domain.Entities.Cart;

try
{
    var builder = WebApplication.CreateBuilder(args);

    // Настройка Serilog из конфигурации
    builder.Host.UseSerilog((context, services, configuration) => configuration
        .ReadFrom.Configuration(context.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console()
        .WriteTo.File("logs/log-.txt", rollingInterval: RollingInterval.Day, retainedFileCountLimit: 7));

    Log.Information("Starting web application");

// Получаем UriData из конфигурации
var uriData = builder.Configuration.GetSection("UriData").Get<UriData>() ?? new UriData();

// Register custom services
Web_353501_Slusar.UI.Extensions.HostingExtensions.RegisterCustomServices(builder);

// Register HTTP clients for API services
builder.Services.AddHttpClient<Web_353501_Slusar.UI.Services.ProductService.IProductService, Web_353501_Slusar.UI.Services.ProductService.ApiProductService>(opt => 
{
    opt.BaseAddress = new Uri(uriData.ApiUri + "dish");
    opt.Timeout = TimeSpan.FromSeconds(10);
});
builder.Services.AddHttpClient<Web_353501_Slusar.UI.Services.CategoryService.ICategoryService, Web_353501_Slusar.UI.Services.CategoryService.ApiCategoryService>(opt => 
{
    opt.BaseAddress = new Uri(uriData.ApiUri + "categories");
    opt.Timeout = TimeSpan.FromSeconds(10);
});

// Add services to the container.
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddHttpContextAccessor();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});
builder.Services.AddScoped<CartEntity>(sp => Web_353501_Slusar.UI.Services.CartService.SessionCart.GetCart(sp));

// Настройка аутентификации через Keycloak
var keycloakData = builder.Configuration.GetSection("Keycloak").Get<KeycloakData>();
if (keycloakData != null)
{
    builder.Services
        .AddAuthentication(options =>
        {
            options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = "keycloak";
        })
        .AddCookie()
        .AddOpenIdConnect("keycloak", options =>
        {
            options.Authority = $"{keycloakData.Host}/realms/{keycloakData.Realm}";
            options.ClientId = keycloakData.ClientId;
            options.ClientSecret = keycloakData.ClientSecret;
            options.ResponseType = Microsoft.IdentityModel.Protocols.OpenIdConnect.OpenIdConnectResponseType.Code;
            options.Scope.Add("openid");
            options.SaveTokens = true;
            options.RequireHttpsMetadata = false; // позволяет обращаться к локальному Keycloak по http
            options.MetadataAddress = $"{keycloakData.Host}/realms/{keycloakData.Realm}/.well-known/openid-configuration";
            options.GetClaimsFromUserInfoEndpoint = true;
        });
}

// Политика авторизации для администраторов
builder.Services.AddAuthorization(opt =>
    opt.AddPolicy("admin", p => p.RequireClaim("role", "POWER-USER")));

// EF Core SQLite
var connection = builder.Configuration.GetConnectionString("Default")!;
var dataDir = Path.Combine(builder.Environment.ContentRootPath, "App_Data");
Directory.CreateDirectory(dataDir);
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connection));

var app = builder.Build();

// Ensure DB
using (var scope = app.Services.CreateScope())
{
	var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
	db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

// Middleware для логирования запросов с кодом состояния не 2XX
app.UseMiddleware<ErrorLoggingMiddleware>();

app.UseSession();
app.UseAuthentication();
app.UseAuthorization();

// Map MVC default route and Razor Pages
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "root",
    pattern: string.Empty,
    defaults: new { controller = "Product", action = "Index" });
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Product}/{action=Index}/{id?}");

app.MapRazorPages()
    .RequireAuthorization("admin");

app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}
