using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Services.ProductService;

namespace Web_353501_Slusar.UI.Areas.Admin.Pages.Dishes;

public class DetailsModel : PageModel
{
    private readonly IProductService _productService;

    public DetailsModel(IProductService productService)
    {
        _productService = productService;
    }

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
}
