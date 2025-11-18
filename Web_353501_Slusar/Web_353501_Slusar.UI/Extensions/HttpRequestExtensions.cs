namespace Web_353501_Slusar.UI.Extensions;

public static class HttpRequestExtensions
{
    public static bool IsAjaxRequest(this Microsoft.AspNetCore.Http.HttpRequest request)
    {
        if (request == null)
            throw new ArgumentNullException(nameof(request));

        return request.Headers["X-Requested-With"] == "XMLHttpRequest";
    }
}

