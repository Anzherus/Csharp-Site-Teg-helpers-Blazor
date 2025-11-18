using Microsoft.AspNetCore.Mvc;
using Web_353501_Slusar.UI.Services.ProductService;
using Web_353501_Slusar.UI.Services.CategoryService;
using Web_353501_Slusar.Domain.Entities;

namespace Web_353501_Slusar.UI.Controllers;

[Area("Admin")]
public class DishesController : Controller
{
    private readonly IProductService _productService;
    private readonly ICategoryService _categoryService;

    public DishesController(IProductService productService, ICategoryService categoryService)
    {
        _productService = productService;
        _categoryService = categoryService;
    }

    // GET: Admin/Dishes
    public async Task<IActionResult> Index(string? category, int pageNo = 1, string? searchString = null)
    {
        ViewBag.CurrentCategory = category;
        ViewBag.CurrentSearch = searchString;
        
        // Для администрирования запрашиваем все блюда (pageSize = 100)
        var response = await _productService.GetProductListAsync(category, pageNo, 100);
        if (response.Successfull)
        {
            var dishes = response.Data?.Items ?? new List<Dish>();
            
            // Фильтрация по поиску если есть
            if (!string.IsNullOrEmpty(searchString))
            {
                dishes = dishes.Where(d => d.Name.Contains(searchString, StringComparison.OrdinalIgnoreCase) ||
                                         (!string.IsNullOrEmpty(d.Description) && d.Description.Contains(searchString, StringComparison.OrdinalIgnoreCase)))
                              .ToList();
            }
            
            ViewBag.Dishes = dishes;
            ViewBag.TotalPages = response.Data?.TotalPages ?? 1;
            ViewBag.CurrentPage = pageNo;
        }
        else
        {
            ViewBag.Dishes = new List<Dish>();
            ViewBag.TotalPages = 1;
            ViewBag.CurrentPage = 1;
        }
        
        // Загружаем категории для фильтра
        await LoadCategories();
        return View();
    }

    // GET: Admin/Dishes/Dashboard
    public async Task<IActionResult> Dashboard()
    {
        var dishesResponse = await _productService.GetProductListAsync(null, 1, 100);
        var categoriesResponse = await _categoryService.GetCategoryListAsync();
        
        var dishes = dishesResponse.Successfull ? dishesResponse.Data?.Items ?? new List<Dish>() : new List<Dish>();
        var categories = categoriesResponse.Successfull ? categoriesResponse.Data ?? new List<Category>() : new List<Category>();
        
        ViewBag.TotalDishes = dishes.Count;
        ViewBag.TotalCategories = categories.Count;
        ViewBag.DishesWithImages = dishes.Count(d => !string.IsNullOrEmpty(d.Image));
        ViewBag.AverageCalories = dishes.Any() ? (int)dishes.Average(d => d.Calories) : 0;
        ViewBag.MaxCalories = dishes.Any() ? dishes.Max(d => d.Calories) : 0;
        ViewBag.MinCalories = dishes.Any() ? dishes.Min(d => d.Calories) : 0;
        
        // Статистика по категориям
        var categoryStats = categories.Select(c => new
        {
            Category = c,
            Count = dishes.Count(d => d.CategoryId == c.Id)
        }).ToList();
        
        ViewBag.CategoryStats = categoryStats;
        ViewBag.RecentDishes = dishes.OrderByDescending(d => d.Id).Take(5).ToList();
        
        return View();
    }

    // GET: Admin/Dishes/Create
    public async Task<IActionResult> Create()
    {
        await LoadCategories();
        return View();
    }

    // POST: Admin/Dishes/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Dish dish, IFormFile? image)
    {
        if (ModelState.IsValid)
        {
            var response = await _productService.CreateProductAsync(dish, image);
            if (response.Successfull)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", response.ErrorMessage ?? "Ошибка при создании блюда");
        }
        await LoadCategories();
        return View(dish);
    }

    // GET: Admin/Dishes/Edit/5
    public async Task<IActionResult> Edit(int? id)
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

        await LoadCategories();
        return View(response.Data);
    }

    // POST: Admin/Dishes/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, Dish dish, IFormFile? image)
    {
        if (id != dish.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            var response = await _productService.UpdateProductAsync(dish.Id, dish, image);
            if (response.Successfull)
            {
                return RedirectToAction(nameof(Index));
            }
            ModelState.AddModelError("", response.ErrorMessage ?? "Ошибка при обновлении блюда");
        }
        await LoadCategories();
        return View(dish);
    }

    // GET: Admin/Dishes/Details/5
    public async Task<IActionResult> Details(int? id)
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

        return View(response.Data);
    }

    // GET: Admin/Dishes/Delete/5
    public async Task<IActionResult> Delete(int? id)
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

        return View(response.Data);
    }

    // POST: Admin/Dishes/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var response = await _productService.DeleteProductAsync(id);
        if (response.Successfull)
        {
            return RedirectToAction(nameof(Index));
        }
        ModelState.AddModelError("", response.ErrorMessage ?? "Ошибка при удалении блюда");
        return View();
    }

    private async Task LoadCategories()
    {
        var categoriesResponse = await _categoryService.GetCategoryListAsync();
        if (categoriesResponse.Successfull)
        {
            ViewBag.Categories = categoriesResponse.Data ?? new List<Category>();
        }
        else
        {
            ViewBag.Categories = new List<Category>();
        }
    }
}
