using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using Web_353501_Slusar.UI.HelperClasses;
using Web_353501_Slusar.UI.Models;
using Web_353501_Slusar.UI.Services.Authentication;
using Web_353501_Slusar.UI.Services.FileService;

namespace Web_353501_Slusar.UI.Controllers;

public class AccountController : Controller
{
    private readonly IHttpContextAccessor _contextAccessor;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ITokenAccessor _tokenAccessor;
    private readonly IOptions<KeycloakData> _options;
    private readonly IFileService _fileService;

    public AccountController(
        IHttpContextAccessor contextAccessor,
        IHttpClientFactory httpClientFactory,
        ITokenAccessor tokenAccessor,
        IOptions<KeycloakData> options,
        IFileService fileService)
    {
        _contextAccessor = contextAccessor;
        _httpClientFactory = httpClientFactory;
        _tokenAccessor = tokenAccessor;
        _options = options;
        _fileService = fileService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        // Если пользователь уже авторизован, перенаправляем на главную
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        // Перенаправление на Keycloak для аутентификации
        await HttpContext.ChallengeAsync(
            "keycloak",
            new AuthenticationProperties { RedirectUri = returnUrl ?? Url.Action("Index", "Home") ?? "/" });
        return new EmptyResult();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        return await PerformLogout();
    }

    [HttpGet]
    [ActionName("Logout")]
    public async Task<IActionResult> LogoutGet()
    {
        return await PerformLogout();
    }

    private async Task<IActionResult> PerformLogout()
    {
        try
        {
            // Выход из Cookie схемы
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            
            // Выход из Keycloak (если нужно)
            try
            {
                await HttpContext.SignOutAsync("keycloak",
                    new AuthenticationProperties { RedirectUri = Url.Action("Index", "Home") ?? "/" });
            }
            catch
            {
                // Игнорируем ошибки выхода из Keycloak
            }
        }
        catch
        {
            // Логируем ошибку, но всё равно перенаправляем
            // В продакшене здесь должно быть логирование
        }
        
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Register()
    {
        return View(new RegisterUserViewModel());
    }

    [HttpPost]
    [AutoValidateAntiforgeryToken]
    public async Task<IActionResult> Register(RegisterUserViewModel user)
    {
        if (ModelState.IsValid)
        {
            if (user == null)
            {
                return BadRequest();
            }

            var httpClient = _httpClientFactory.CreateClient();
            
            try
            {
                await _tokenAccessor.SetAuthorizationHeaderAsync(httpClient, true);
            }
            catch
            {
                return Unauthorized();
            }

            var avatarUrl = "/images/default-profile-picture.png";
            // Сохранить Avatar, если аватар был передан при регистрации
            if (user.Avatar != null)
            {
                avatarUrl = "/" + await _fileService.SaveFileAsync(user.Avatar);
            }

            // Подготовка данных нового пользователя
            var newUser = new CreateUserModel();
            newUser.Attributes.Add("avatar", avatarUrl);
            newUser.Email = user.Email;
            newUser.Username = user.Email;
            newUser.Credentials.Add(new UserCredentials { Value = user.Password });

            // Keycloak user endpoint
            var requestUri = $"{_options.Value.Host}/admin/realms/{_options.Value.Realm}/users";

            // Подготовить контент запроса
            var serializerOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            };
            var userData = JsonSerializer.Serialize(newUser, serializerOptions);
            HttpContent content = new StringContent(userData, Encoding.UTF8, "application/json");

            // Отправить запрос
            var response = await httpClient.PostAsync(requestUri, content);

            if (response.IsSuccessStatusCode)
            {
                return Redirect(Url.Action("Index", "Home") ?? "/");
            }
            else
            {
                return BadRequest(response.StatusCode);
            }
        }

        return View(user);
    }
}

// Вспомогательные классы для создания пользователя в Keycloak
class UserCredentials
{
    public string Type { get; set; } = "password";
    public bool Temporary { get; set; } = false;
    public string Value { get; set; } = string.Empty;
}

class CreateUserModel
{
    public Dictionary<string, string> Attributes { get; set; } = new();
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public bool Enabled { get; set; } = true;
    public bool EmailVerified { get; set; } = true;
    public List<UserCredentials> Credentials { get; set; } = new();
}

