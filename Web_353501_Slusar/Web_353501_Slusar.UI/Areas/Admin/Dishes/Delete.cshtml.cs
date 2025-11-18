using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Services.ProductService;

namespace Web_353501_Slusar.UI.Areas.Admin.Pages.Dishes;

public class DeleteModel : PageModel
{
    private readonly IProductService _productService;

    public DeleteModel(IProductService productService)
    {
        _productService = productService;
    }

    [BindProperty]
    public Dish Dish { get; set; } = default!;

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
        return Page();
    }

    public async Task<IActionResult> OnPostAsync(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var response = await _productService.DeleteProductAsync(id.Value);
        if (response.Successfull)
        {
            return RedirectToPage("./Index");
        }

        ModelState.AddModelError("", response.ErrorMessage ?? "Ошибка при удалении блюда");
        return Page();
    }
}
