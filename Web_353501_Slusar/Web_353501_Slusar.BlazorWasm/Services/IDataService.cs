using Web_353501_Slusar.Domain.Entities;

namespace Web_353501_Slusar.BlazorWasm.Services;

public interface IDataService
{
    // Событие, генерируемое при изменении данных
    event Action DataLoaded;

    // Список категорий объектов
    List<Category> Categories { get; set; }

    // Список объектов
    List<Dish> Dishes { get; set; }

    // Признак успешного ответа на запрос к Api
    bool Success { get; set; }

    // Сообщение об ошибке
    string ErrorMessage { get; set; }

    // Количество страниц списка
    int TotalPages { get; set; }

    // Номер текущей страницы
    int CurrentPage { get; set; }

    // Фильтр по категории
    Category? SelectedCategory { get; set; }

    /// <summary>
    /// Получение списка всех объектов
    /// </summary>
    /// <param name="pageNo">номер страницы списка</param>
    Task GetProductListAsync(int pageNo = 1);

    /// <summary>
    /// Получение списка категорий
    /// </summary>
    Task GetCategoryListAsync();
}
