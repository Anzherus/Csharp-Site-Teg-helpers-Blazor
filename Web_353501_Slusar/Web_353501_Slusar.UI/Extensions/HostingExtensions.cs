using Web_353501_Slusar.UI.HelperClasses;
using Web_353501_Slusar.UI.Services.Authentication;
using Web_353501_Slusar.UI.Services.FileService;

namespace Web_353501_Slusar.UI.Extensions;

public static class HostingExtensions
{
    public static void RegisterCustomServices(this WebApplicationBuilder builder)
    {
        // Services will be registered here
        // Временно используем Memory сервисы вместо API сервисов
        builder.Services.AddScoped<Web_353501_Slusar.UI.Services.CategoryService.ICategoryService, Web_353501_Slusar.UI.Services.CategoryService.MemoryCategoryService>();
        builder.Services.AddScoped<Web_353501_Slusar.UI.Services.ProductService.IProductService, Web_353501_Slusar.UI.Services.ProductService.MemoryProductService>();
        
        // Регистрация конфигурации Keycloak
        builder.Services.Configure<KeycloakData>(builder.Configuration.GetSection("Keycloak"));
        
        // Регистрация сервиса для работы с токенами
        builder.Services.AddHttpClient();
        builder.Services.AddScoped<ITokenAccessor, KeycloakTokenAccessor>();
        
        // Регистрация файлового сервиса
        builder.Services.AddScoped<IFileService, LocalFileService>();
    }
}
