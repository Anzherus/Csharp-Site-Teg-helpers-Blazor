using System.Text;
using System.Text.Json;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;
using Web_353501_Slusar.UI.Services.Authentication;

namespace Web_353501_Slusar.UI.Services.ProductService;

public class ApiProductService : IProductService
{
    private readonly HttpClient _httpClient;
    private readonly string _pageSize;
    private readonly JsonSerializerOptions _serializerOptions;
    private readonly ILogger<ApiProductService> _logger;
    private readonly ITokenAccessor _tokenAccessor;

    public ApiProductService(HttpClient httpClient, IConfiguration configuration, ILogger<ApiProductService> logger, ITokenAccessor tokenAccessor)
    {
        _httpClient = httpClient;
        _pageSize = configuration.GetSection("ItemsPerPage").Value ?? "3";
        _serializerOptions = new JsonSerializerOptions()
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };
        _logger = logger;
        _tokenAccessor = tokenAccessor;
    }

    public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
    {
        return await GetProductListAsync(categoryNormalizedName, pageNo, int.Parse(_pageSize));
    }

    public async Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo, int pageSize)
    {
        // подготовка URL запроса
        var queryParams = new List<string>();
        
        if (!string.IsNullOrEmpty(categoryNormalizedName))
        {
            queryParams.Add($"category={categoryNormalizedName}");
        }
        
        if (pageNo > 1)
        {
            queryParams.Add($"pageNo={pageNo}");
        }
        
        queryParams.Add($"pageSize={pageSize}");
        
        var queryString = queryParams.Count > 0 ? "?" + string.Join("&", queryParams) : "";
        var url = $"{_httpClient.BaseAddress?.AbsoluteUri.TrimEnd('/')}{queryString}";

        // отправить запрос к API
        var response = await _httpClient.GetAsync(url);

        if (response.IsSuccessStatusCode)
        {
            try
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<ListModel<Dish>>>(_serializerOptions) ?? 
                       ResponseData<ListModel<Dish>>.Error("Failed to deserialize response");
            }
            catch (JsonException ex)
            {
                _logger.LogError($"-----> Ошибка: {ex.Message}");
                return ResponseData<ListModel<Dish>>.Error($"Ошибка: {ex.Message}");
            }
        }
        
        _logger.LogError($"-----> Данные не получены от сервера. Error: {response.StatusCode.ToString()}");
        return ResponseData<ListModel<Dish>>.Error($"Данные не получены от сервера. Error: {response.StatusCode.ToString()}");
    }

    public async Task<ResponseData<Dish>> GetProductByIdAsync(int id)
    {
        var baseUrl = _httpClient.BaseAddress?.ToString().TrimEnd('/');
        var response = await _httpClient.GetAsync($"{baseUrl}/{id}");
        
        if (response.IsSuccessStatusCode)
        {
            try
            {
                return await response.Content.ReadFromJsonAsync<ResponseData<Dish>>(_serializerOptions) ?? 
                       ResponseData<Dish>.Error("Failed to deserialize response");
            }
            catch (JsonException ex)
            {
                _logger.LogError($"-----> Ошибка: {ex.Message}");
                return ResponseData<Dish>.Error($"Ошибка: {ex.Message}");
            }
        }
        
        _logger.LogError($"-----> Данные не получены от сервера. Error: {response.StatusCode.ToString()}");
        return ResponseData<Dish>.Error($"Данные не получены от сервера. Error: {response.StatusCode.ToString()}");
    }

    public async Task<ResponseData<Dish>> UpdateProductAsync(int id, Dish product, IFormFile? formFile)
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
        try
        {
            await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient, false);
        }
        catch (Exception e)
        {
            return ResponseData<Dish>.Error($"Объект не обновлен. Error: {e.Message}");
        }
        
        var baseUrl = _httpClient.BaseAddress?.ToString().TrimEnd('/');
        var request = new HttpRequestMessage
        {
            Method = HttpMethod.Put,
            RequestUri = new Uri($"{baseUrl}/{id}")
        };

        var content = new MultipartFormDataContent();
        
        // Добавить файл изображения
        if (formFile != null)
        {
            var streamContent = new StreamContent(formFile.OpenReadStream());
            content.Add(streamContent, "file", formFile.FileName);
        }
        
        // Добавить объект
        var data = new StringContent(JsonSerializer.Serialize(product, _serializerOptions), Encoding.UTF8, "application/json");
        content.Add(data, "dish");
        
        request.Content = content;
        
        var response = await _httpClient.SendAsync(request, CancellationToken.None);
        
        if (response.IsSuccessStatusCode)
        {
            var responseData = await response.Content.ReadFromJsonAsync<ResponseData<Dish>>(_serializerOptions);
            return responseData ?? ResponseData<Dish>.Error("Failed to deserialize response");
        }
        
        _logger.LogError($"-----> object not updated. Error: {response.StatusCode.ToString()}");
        return ResponseData<Dish>.Error($"Объект не обновлен. Error: {response.StatusCode.ToString()}");
    }

    public async Task<ResponseData<Dish>> DeleteProductAsync(int id)
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
        try
        {
            await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient, false);
        }
        catch (Exception e)
        {
            return ResponseData<Dish>.Error($"Объект не удален. Error: {e.Message}");
        }
        
        var baseUrl = _httpClient.BaseAddress?.ToString().TrimEnd('/');
        var response = await _httpClient.DeleteAsync($"{baseUrl}/{id}");
        
        if (response.IsSuccessStatusCode)
        {
            var responseData = await response.Content.ReadFromJsonAsync<ResponseData<Dish>>(_serializerOptions);
            return responseData ?? ResponseData<Dish>.Error("Failed to deserialize response");
        }
        
        _logger.LogError($"-----> object not deleted. Error: {response.StatusCode.ToString()}");
        return ResponseData<Dish>.Error($"Объект не удален. Error: {response.StatusCode.ToString()}");
    }

    public async Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
        try
        {
            await _tokenAccessor.SetAuthorizationHeaderAsync(_httpClient, false);
        }
        catch (Exception e)
        {
            return ResponseData<Dish>.Error($"Объект не добавлен. Error: {e.Message}");
        }
        
        product.Image = "Images/noimage.jpg";
        var request = new HttpRequestMessage
        {
            Method = HttpMethod.Post,
            RequestUri = _httpClient.BaseAddress
        };

        var content = new MultipartFormDataContent();
        
        // Добавить файл изображения
        if (formFile != null)
        {
            var streamContent = new StreamContent(formFile.OpenReadStream());
            content.Add(streamContent, "file", formFile.FileName);
        }
        
        // Добавить объект
        var data = new StringContent(JsonSerializer.Serialize(product, _serializerOptions), Encoding.UTF8, "application/json");
        content.Add(data, "dish");
        
        request.Content = content;
        
        var response = await _httpClient.SendAsync(request, CancellationToken.None);
        
        if (response.IsSuccessStatusCode)
        {
            var responseData = await response.Content.ReadFromJsonAsync<ResponseData<Dish>>(_serializerOptions);
            return responseData ?? ResponseData<Dish>.Error("Failed to deserialize response");
        }
        
        _logger.LogError($"-----> object not created. Error: {response.StatusCode.ToString()}");
        return ResponseData<Dish>.Error($"Объект не добавлен. Error: {response.StatusCode.ToString()}");
    }
}
