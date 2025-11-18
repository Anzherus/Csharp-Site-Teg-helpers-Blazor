namespace Web_353501_Slusar.Domain.Entities;

public class Dish
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;

    // Связь с категорией (один-ко-многим): допускается отсутствие навигационного свойства
    public int CategoryId { get; set; }
    public Category? Category { get; set; }

    // Количественное поле для вычислений
    public int Calories { get; set; }

    // Информация об изображении (может быть пустым путём) и MIME-тип
    public string? Image { get; set; }
    public string MimeType { get; set; } = "image/jpeg";
}


