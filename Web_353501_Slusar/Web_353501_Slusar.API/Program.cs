using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Hybrid;
using Web_353501_Slusar.API.Data;
using Web_353501_Slusar.API.Use_Cases;
using Web_353501_Slusar.API.Models;
using MediatR;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authentication.JwtBearer;

var builder = WebApplication.CreateBuilder(args);

// Добавление сервисов в контейнер DI
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(Program).Assembly));
builder.Services.AddHttpContextAccessor();
builder.Services.AddHybridCache();
builder.Services.AddStackExchangeRedisCache(opt =>
{
    opt.InstanceName = "labs_";
    opt.Configuration = builder.Configuration.GetConnectionString("Redis");
});

// Подключение Entity Framework
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<AppDbContext>(options => 
    options.UseSqlite(connectionString));

// Настройка аутентификации через Keycloak
var authServer = builder.Configuration
    .GetSection("AuthServer")
    .Get<AuthServerData>();

if (authServer != null)
{
    builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        .AddJwtBearer(JwtBearerDefaults.AuthenticationScheme, o =>
        {
            // Адрес метаданных конфигурации OpenID
            o.MetadataAddress = $"{authServer.Host}/realms/{authServer.Realm}/.well-known/openid-configuration";
            // Authority сервера аутентификации
            o.Authority = $"{authServer.Host}/realms/{authServer.Realm}";
            // Audience для токена JWT
            o.Audience = "account";
            // Запретить HTTPS для использования локальной версии Keycloak
            // В рабочем проекте должно быть true
            o.RequireHttpsMetadata = false;
        });
}

// Политика авторизации для администраторов
builder.Services.AddAuthorization(opt =>
{
    opt.AddPolicy("admin", p => p.RequireClaim("role", "POWER-USER"));
});

// Конфигурация OpenAPI/Swagger
builder.Services.AddOpenApi();

var app = builder.Build();

// Конвейер обработки HTTP-запросов
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Инициализация базы данных начальными данными
await DbInitializer.SeedData(app);

// Группа конечных точек (Minimal API) для блюд
var group = app.MapGroup("/api/dishes")
    .WithTags("Dishes")
    .DisableAntiforgery()
    .RequireAuthorization("admin");

group.MapGet("/{category:alpha?}",
    async (IMediator mediator,
        HybridCache cache,
        string? category,
        int pageNo = 1,
        int pageSize = 3,
        CancellationToken cancellationToken = default) =>
    {
        var cacheKey = $"dishes_{category ?? "all"}_{pageNo}_{pageSize}";
        var data = await cache.GetOrCreateAsync(
            cacheKey,
            async token => await mediator.Send(new GetListOfProducts(category, pageNo, pageSize), token),
            cancellationToken: cancellationToken,
            options: new HybridCacheEntryOptions
            {
                Expiration = TimeSpan.FromMinutes(1),
                LocalCacheExpiration = TimeSpan.FromSeconds(30)
            });

        return TypedResults.Ok(data);
    })
    .WithName("GetAllDishes")
    .WithOpenApi()
    .AllowAnonymous();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

// Демонстрационный эндпоинт прогноза погоды
app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
