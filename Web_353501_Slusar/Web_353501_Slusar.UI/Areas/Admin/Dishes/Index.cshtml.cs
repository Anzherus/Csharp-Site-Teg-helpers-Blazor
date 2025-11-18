using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.UI.Services.ProductService;

namespace Web_353501_Slusar.UI.Areas.Admin.Pages.Dishes;

public class IndexModel : PageModel
{
    private readonly IProductService _productService;

    public IndexModel(IProductService productService)
    {
        _productService = productService;
    }

    public IList<Dish> Dish { get; set; } = default!;

    public async Task OnGetAsync()
    {
        var response = await _productService.GetProductListAsync(null);
        if (response.Successfull)
        {
            Dish = response.Data?.Items ?? new List<Dish>();
        }
        else
        {
            Dish = new List<Dish>();
        }
    }
}
