using Microsoft.AspNetCore.Mvc;
using Web_353501_Slusar.UI.Services.ProductService;
using Web_353501_Slusar.UI.Services.CategoryService;
using Web_353501_Slusar.UI.Extensions;
using Web_353501_Slusar.Domain.Entities;

namespace Web_353501_Slusar.UI.Controllers;

[Route("[controller]")]
public class ProductController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public ProductController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    [HttpGet("")]
    [HttpGet("Index")]
    [HttpGet("~/Catalog")]
    [HttpGet("~/Catalog/{category}")]
    public async Task<IActionResult> Index(string? category, int pageNo = 1)
    {
        var categoriesResponse = await _categoryService.GetCategoryListAsync();
        var productResponse = await _productService.GetProductListAsync(category, pageNo);
        if (!productResponse.Successfull)
            return NotFound(productResponse.ErrorMessage);

        var categories = categoriesResponse.Data ?? new List<Category>();
        ViewData["categories"] = categories;
        ViewData["currentCategory"] = categories.FirstOrDefault(c => c.NormalizedName == category)?.Name ?? "Все";

        // Проверяем AJAX запрос
        if (Request.IsAjaxRequest())
        {
            return PartialView("_ListPartial", productResponse.Data);
        }

        return View(productResponse.Data);
    }
}


