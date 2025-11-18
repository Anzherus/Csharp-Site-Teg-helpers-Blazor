using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Services.ProductService;
using Web_353501_Slusar.UI.Services.CategoryService;

namespace Web_353501_Slusar.UI.Areas.Admin.Pages.Dishes;

public class EditModel : PageModel
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public EditModel(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    [BindProperty]
    public Dish Dish { get; set; } = default!;

    [BindProperty]
    public IFormFile? Image { get; set; }

    public List<Category> Categories { get; set; } = new();

    public async Task<IActionResult> OnGetAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var response = await _productService.GetProductByIdAsync(id.Value);
        if (!response.Successfull || response.Data == null)
        {
            return NotFound();
        }

        Dish = response.Data;
        await LoadCategoriesAsync();
        return Page();
    }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
        {
            await LoadCategoriesAsync();
            return Page();
        }

        var response = await _productService.UpdateProductAsync(Dish.Id, Dish, Image);
        if (response.Successfull)
        {
            return RedirectToPage("./Index");
        }

        ModelState.AddModelError("", response.ErrorMessage ?? "Ошибка при обновлении блюда");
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
