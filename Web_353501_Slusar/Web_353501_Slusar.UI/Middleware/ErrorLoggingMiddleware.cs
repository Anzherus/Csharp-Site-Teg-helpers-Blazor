using Serilog;

namespace Web_353501_Slusar.UI.Middleware;

/// <summary>
/// Middleware для логирования всех HTTP-запросов, ответ на которые имеет код состояния отличный от 2XX
/// </summary>
public class ErrorLoggingMiddleware
{
    private readonly RequestDelegate _next;

    public ErrorLoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Выполняем следующий middleware в цепочке
        await _next(context);

        // Проверяем код состояния ответа
        var statusCode = context.Response.StatusCode;
        
        // Логируем только если код состояния не в диапазоне 200-299 (не 2XX)
        if (statusCode < 200 || statusCode >= 300)
        {
            var requestedUrl = context.Request.Path + context.Request.QueryString;
            Log.Information("---> request {RequestUrl} returns {StatusCode}", requestedUrl, statusCode);
        }
    }
}

