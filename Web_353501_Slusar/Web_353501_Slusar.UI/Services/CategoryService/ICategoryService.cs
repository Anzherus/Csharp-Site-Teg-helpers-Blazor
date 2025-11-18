using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;

namespace Web_353501_Slusar.UI.Services.CategoryService;

public interface ICategoryService
{
	/// <summary>
	/// Получение списка всех категорий
	/// </summary>
	public Task<ResponseData<List<Category>>> GetCategoryListAsync();
}
