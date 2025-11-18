using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Services.ProductService;
using Web_353501_Slusar.UI.Services.CategoryService;

namespace Web_353501_Slusar.UI.Areas.Admin.Pages.Dishes;

public class CreateModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public CreateModel(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    public IActionResult OnGet()
    {
        // Временно убираем загрузку категорий для тестирования
        Categories = new List<Category>();
        return Page();
    }

    [BindProperty]
    public Dish Dish { get; set; } = default!;

    [BindProperty]
    public IFormFile? Image { get; set; }

    public List<Category> Categories { get; set; } = new();

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        var response = await _productService.CreateProductAsync(Dish, Image);
        if (response.Successfull)
        {
            return RedirectToPage("./Index");
        }

        ModelState.AddModelError("", response.ErrorMessage ?? "Ошибка при создании блюда");
        await LoadCategoriesAsync();
        return Page();
    }

    private async Task LoadCategoriesAsync()
    {
        var categoriesResponse = await _categoryService.GetCategoryListAsync();
        if (categoriesResponse.Successfull)
        {
            Categories = categoriesResponse.Data ?? new List<Category>();
        }
    }
}
