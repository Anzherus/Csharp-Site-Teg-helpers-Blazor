using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Web_353501_Slusar.BlazorWasm;
using Web_353501_Slusar.BlazorWasm.Services;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<App>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");

// Настройка HttpClient с базовым адресом API
var apiUri = builder.Configuration["UriData:ApiUri"] ?? "http://localhost:5005/api/";
builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(apiUri) });

// Регистрация сервиса данных
builder.Services.AddScoped<IDataService, DataService>();

builder.Services.AddOidcAuthentication(options =>
{
    // Используем настройки Keycloak
    builder.Configuration.Bind("Keycloak", options.ProviderOptions);
});

await builder.Build().RunAsync();
