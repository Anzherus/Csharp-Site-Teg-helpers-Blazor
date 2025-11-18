using System.Net.Http.Json;
using System.Text;
using System.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Authentication;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;

namespace Web_353501_Slusar.BlazorWasm.Services;

public class DataService : IDataService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;
    private readonly IAccessTokenProvider _tokenProvider;
    private readonly string _pageSize;

    public event Action? DataLoaded;

    public List<Category> Categories { get; set; } = new();
    public List<Dish> Dishes { get; set; } = new();
    public bool Success { get; set; }
    public string ErrorMessage { get; set; } = string.Empty;
    public int TotalPages { get; set; }
    public int CurrentPage { get; set; }
    public Category? SelectedCategory { get; set; }

    public DataService(HttpClient httpClient, IConfiguration configuration, IAccessTokenProvider tokenProvider)
    {
        _httpClient = httpClient;
        _configuration = configuration;
        _tokenProvider = tokenProvider;
        _pageSize = configuration["ItemsPerPage"] ?? "3";
    }

    public async Task GetProductListAsync(int pageNo = 1)
    {
        var route = new StringBuilder("dish");

        List<string> queryParams = new();

        // добавить категорию в маршрут
        if (SelectedCategory is not null)
        {
            queryParams.Add($"category={HttpUtility.UrlEncode(SelectedCategory.NormalizedName)}");
        }

        // добавить номер страницы в маршрут
        if (pageNo > 1)
        {
            queryParams.Add($"pageNo={pageNo}");
        }

        // добавить размер страницы
        if (!_pageSize.Equals("3"))
        {
            queryParams.Add($"pageSize={_pageSize}");
        }

        // добавить строку запроса в Url
        if (queryParams.Count > 0)
        {
            route.Append("?");
            route.Append(string.Join("&", queryParams));
        }

        try
        {
            // Получаем токен
            var tokenRequest = await _tokenProvider.RequestAccessToken();
            if (tokenRequest.TryGetToken(out var token))
            {
                _httpClient.DefaultRequestHeaders.Authorization =
                    new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", token.Value);
            }

            var response = await _httpClient.GetFromJsonAsync<ResponseData<ListModel<Dish>>>(route.ToString());

            if (response?.Successfull == true && response.Data != null)
            {
                Dishes = response.Data.Items;
                TotalPages = response.Data.TotalPages;
                CurrentPage = response.Data.CurrentPage;
                Success = true;
                ErrorMessage = string.Empty;
            }
            else
            {
                Success = false;
                ErrorMessage = response?.ErrorMessage ?? "Unknown error";
                Dishes = new();
            }
        }
        catch (Exception ex)
        {
            Success = false;
            ErrorMessage = ex.Message;
            Dishes = new();
        }

        DataLoaded?.Invoke();
    }

    public async Task GetCategoryListAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<ResponseData<List<Category>>>("categories");

            if (response?.Successfull == true && response.Data != null)
            {
                Categories = response.Data;
                Success = true;
                ErrorMessage = string.Empty;
            }
            else
            {
                Success = false;
                ErrorMessage = response?.ErrorMessage ?? "Unknown error";
                Categories = new();
            }
        }
        catch (Exception ex)
        {
            Success = false;
            ErrorMessage = ex.Message;
            Categories = new();
        }
    }
}
