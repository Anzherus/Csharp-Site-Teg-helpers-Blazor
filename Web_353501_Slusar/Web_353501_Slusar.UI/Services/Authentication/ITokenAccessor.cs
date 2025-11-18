namespace Web_353501_Slusar.UI.Services.Authentication;

public interface ITokenAccessor
{
    /// <summary>
    /// Добавление заголовка Authorization : bearer
    /// </summary>
    /// <param name="httpClient">HttpClient, в который добавляется заголовок</param>
    /// <param name="isClient">если true - получить токен клиента; если false - получить токен пользователя</param>
    /// <returns></returns>
    Task SetAuthorizationHeaderAsync(HttpClient httpClient, bool isClient);
}

