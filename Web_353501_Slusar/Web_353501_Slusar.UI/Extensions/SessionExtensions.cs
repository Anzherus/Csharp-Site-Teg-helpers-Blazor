using System.Text.Json;
using System.Text.Json.Serialization;

namespace Web_353501_Slusar.UI.Extensions;

/// <summary>
/// Расширяющие методы для работы с сессией
/// </summary>
public static class SessionExtensions
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = null, // Сохраняем оригинальные имена свойств (PascalCase)
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
        ReferenceHandler = ReferenceHandler.IgnoreCycles,
        WriteIndented = false,
        IncludeFields = false
    };

    /// <summary>
    /// Сохранить объект в сессии
    /// </summary>
    public static void Set<T>(this ISession session, string key, T value)
    {
        session.SetString(key, JsonSerializer.Serialize(value, JsonOptions));
    }

    /// <summary>
    /// Получить объект из сессии
    /// </summary>
    public static T? Get<T>(this ISession session, string key)
    {
        var value = session.GetString(key);
        return value == null ? default : JsonSerializer.Deserialize<T>(value, JsonOptions);
    }
}
