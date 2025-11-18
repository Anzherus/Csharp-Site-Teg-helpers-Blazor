using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Options;
using Web_353501_Slusar.UI.HelperClasses;

namespace Web_353501_Slusar.UI.Services.Authentication;

public class KeycloakTokenAccessor(
    IHttpContextAccessor contextAccessor,
    IOptions<KeycloakData> options,
    IHttpClientFactory httpClientFactory) : ITokenAccessor
{
    public async Task SetAuthorizationHeaderAsync(HttpClient httpClient, bool isClient)
    {
        string token = isClient
            ? await GetClientToken()
            : await GetUserToken();
        httpClient
            .DefaultRequestHeaders
            .Authorization = new AuthenticationHeaderValue("bearer", token);
    }

    async Task<string> GetUserToken()
    {
        var context = contextAccessor.HttpContext;
        if (context == null)
        {
            throw new InvalidOperationException("HttpContext недоступен");
        }
        
        var authSession = await context.AuthenticateAsync("keycloak");
        if (authSession?.Principal == null)
        {
            throw new UnauthorizedAccessException("Пользователь неавторизован");
        }
        
        var token = await context.GetTokenAsync("keycloak", "access_token");
        if (string.IsNullOrEmpty(token))
        {
            throw new UnauthorizedAccessException("Токен доступа не найден");
        }
        
        return token;
    }

    async Task<string> GetClientToken()
    {
        var keycloakData = options.Value;
        var httpClient = httpClientFactory.CreateClient();
        
        // Keycloak token endpoint
        var requestUri = $"{keycloakData.Host}/realms/{keycloakData.Realm}/protocol/openid-connect/token";
        
        // Http request content
        HttpContent content = new FormUrlEncodedContent([
            new KeyValuePair<string, string>("client_id", keycloakData.ClientId),
            new KeyValuePair<string, string>("grant_type", "client_credentials"),
            new KeyValuePair<string, string>("client_secret", keycloakData.ClientSecret)
        ]);
        
        // send request
        var response = await httpClient.PostAsync(requestUri, content);
        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Ошибка получения токена клиента: {response.StatusCode}");
        }
        
        // extract access token from response
        var jsonString = await response.Content.ReadAsStringAsync();
        var jsonDoc = JsonDocument.Parse(jsonString);
        var accessToken = jsonDoc.RootElement.GetProperty("access_token").GetString();
        
        if (string.IsNullOrEmpty(accessToken))
        {
            throw new InvalidOperationException("Токен доступа не найден в ответе");
        }
        
        return accessToken;
    }
}

