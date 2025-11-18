using Microsoft.AspNetCore.Mvc;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;

namespace Web_353501_Slusar.UI.Services.ProductService;

public class MemoryProductService : IProductService
{
    private readonly IConfiguration _config;
    private readonly List<Category> _categories;
    private List<Dish> _dishes = new();

    public MemoryProductService([FromServices] IConfiguration config, CategoryService.ICategoryService categoryService)
    {
        _config = config;
        _categories = categoryService.GetCategoryListAsync().Result.Data ?? new List<Category>();
        SetupData();
    }

    private void SetupData()
    {
        _dishes = new List<Dish>
        {
            // soups (3)
            new Dish {Id = 1, Name="Суп-харчо", Description="Очень вкусный, оценён критиками", Calories =200, Image="/images/soup-kharcho.jpg", Category=_categories.Find(c=>c.NormalizedName=="soups")!, CategoryId= _categories.Find(c=>c.NormalizedName=="soups")?.Id ?? 0},
            new Dish {Id = 2, Name="Борщ", Description="Много и вкусно", Calories =330, Image="/images/borsh.jpg", Category=_categories.Find(c=>c.NormalizedName=="soups")!, CategoryId= _categories.Find(c=>c.NormalizedName=="soups")?.Id ?? 0},
            new Dish {Id = 3, Name="Солянка", Description="Мясная сборная", Calories =390, Image="/images/solyanka.jpg", Category=_categories.Find(c=>c.NormalizedName=="soups")!, CategoryId= _categories.Find(c=>c.NormalizedName=="soups")?.Id ?? 0},

            // main-dishes (3)
            new Dish {Id = 4, Name="Котлета пожарская", Description="котлетка с пюрэшкой", Calories =635, Image="/images/pozharskaya-cutlet.jpg", Category=_categories.Find(c=>c.NormalizedName=="main-dishes")!, CategoryId= _categories.Find(c=>c.NormalizedName=="main-dishes")?.Id ?? 0},
            new Dish {Id = 5, Name="Пицца", Description="Сделано итальянскими профи", Calories =540, Image="/images/pizza.jpg", Category=_categories.Find(c=>c.NormalizedName=="main-dishes")!, CategoryId= _categories.Find(c=>c.NormalizedName=="main-dishes")?.Id ?? 0},
            new Dish {Id = 6, Name="Паста Болоньезе", Description="Классическая", Calories =520, Image="/images/pasta-bolognese.jpg", Category=_categories.Find(c=>c.NormalizedName=="main-dishes")!, CategoryId= _categories.Find(c=>c.NormalizedName=="main-dishes")?.Id ?? 0},

            // drinks (3)
            new Dish {Id = 7, Name="Кола", Description="0.5л", Calories =210, Image="/images/cola.jpg", Category=_categories.Find(c=>c.NormalizedName=="drinks")!, CategoryId= _categories.Find(c=>c.NormalizedName=="drinks")?.Id ?? 0},
            new Dish {Id = 8, Name="Чай", Description="Зелёный", Calories =1, Image="/images/tea.jpg", Category=_categories.Find(c=>c.NormalizedName=="drinks")!, CategoryId= _categories.Find(c=>c.NormalizedName=="drinks")?.Id ?? 0},
            new Dish {Id = 9, Name="Кофе", Description="Американо", Calories =5, Image="/images/coffee.jpg", Category=_categories.Find(c=>c.NormalizedName=="drinks")!, CategoryId= _categories.Find(c=>c.NormalizedName=="drinks")?.Id ?? 0},

            // starters (3)
            new Dish {Id = 10, Name="Брускетта", Description="С томатами", Calories =180, Image="/images/bruschetta.jpg", Category=_categories.Find(c=>c.NormalizedName=="starters")!, CategoryId= _categories.Find(c=>c.NormalizedName=="starters")?.Id ?? 0},
            new Dish {Id = 11, Name="Начос", Description="С соусом", Calories =320, Image="/images/nachos.jpg", Category=_categories.Find(c=>c.NormalizedName=="starters")!, CategoryId= _categories.Find(c=>c.NormalizedName=="starters")?.Id ?? 0},
            new Dish {Id = 12, Name="Сырные палочки", Description="Жареные", Calories =410, Image="/images/cheese-sticks.jpg", Category=_categories.Find(c=>c.NormalizedName=="starters")!, CategoryId= _categories.Find(c=>c.NormalizedName=="starters")?.Id ?? 0},

            // salads (3)
            new Dish {Id = 13, Name="Цезарь", Description="С курицей", Calories =360, Image="/images/caesar-salad.jpg", Category=_categories.Find(c=>c.NormalizedName=="salads")!, CategoryId= _categories.Find(c=>c.NormalizedName=="salads")?.Id ?? 0},
            new Dish {Id = 14, Name="Греческий", Description="Овощной", Calories =270, Image="/images/greek-salad.jpg", Category=_categories.Find(c=>c.NormalizedName=="salads")!, CategoryId= _categories.Find(c=>c.NormalizedName=="salads")?.Id ?? 0},
            new Dish {Id = 15, Name="Оливье", Description="Классический", Calories =420, Image="/images/olivier-salad.jpg", Category=_categories.Find(c=>c.NormalizedName=="salads")!, CategoryId= _categories.Find(c=>c.NormalizedName=="salads")?.Id ?? 0},

            // desserts (3)
            new Dish {Id = 16, Name="Чизкейк", Description="Топ", Calories =440, Image="/images/cheesecake.jpg", Category=_categories.Find(c=>c.NormalizedName=="desserts")!, CategoryId= _categories.Find(c=>c.NormalizedName=="desserts")?.Id ?? 0},
            new Dish {Id = 17, Name="Тирамису", Description="Кофейный", Calories =480, Image="/images/tiramisu.jpg", Category=_categories.Find(c=>c.NormalizedName=="desserts")!, CategoryId= _categories.Find(c=>c.NormalizedName=="desserts")?.Id ?? 0},
            new Dish {Id = 18, Name="Мороженое", Description="На выбор", Calories =210, Image="/images/ice-cream.jpg", Category=_categories.Find(c=>c.NormalizedName=="desserts")!, CategoryId= _categories.Find(c=>c.NormalizedName=="desserts")?.Id ?? 0},
        };
    }

    public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo = 1)
    {
        int itemsPerPage = _config.GetValue("ItemsPerPage", 3);
        return GetProductListAsync(categoryNormalizedName, pageNo, itemsPerPage);
    }

    public Task<ResponseData<ListModel<Dish>>> GetProductListAsync(string? categoryNormalizedName, int pageNo, int pageSize)
    {
        var filtered = _dishes
            .Where(d => categoryNormalizedName == null || (d.Category != null && d.Category.NormalizedName.Equals(categoryNormalizedName)))
            .ToList();

        int totalPages = Math.Max(1, (int)Math.Ceiling(filtered.Count / (double)pageSize));
        pageNo = Math.Clamp(pageNo, 1, totalPages);

        var pageItems = filtered
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        var model = new ListModel<Dish>
        {
            Items = pageItems,
            CurrentPage = pageNo,
            TotalPages = totalPages
        };

        return Task.FromResult(ResponseData<ListModel<Dish>>.Success(model));
    }

    public Task<ResponseData<Dish>> GetProductByIdAsync(int id)
    {
        var dish = _dishes.FirstOrDefault(d => d.Id == id);
        if (dish == null)
            return Task.FromResult(ResponseData<Dish>.Error("Not found"));
        return Task.FromResult(ResponseData<Dish>.Success(dish));
    }

    public Task<ResponseData<Dish>> UpdateProductAsync(int id, Dish product, IFormFile? formFile)
    {
        var existingDish = _dishes.FirstOrDefault(d => d.Id == id);
        if (existingDish == null)
            return Task.FromResult(ResponseData<Dish>.Error("Not found"));
        
        // Update properties
        existingDish.Name = product.Name;
        existingDish.Description = product.Description;
        existingDish.Calories = product.Calories;
        existingDish.CategoryId = product.CategoryId;
        
        return Task.FromResult(ResponseData<Dish>.Success(existingDish));
    }

    public Task<ResponseData<Dish>> DeleteProductAsync(int id)
    {
        var dish = _dishes.FirstOrDefault(d => d.Id == id);
        if (dish == null)
            return Task.FromResult(ResponseData<Dish>.Error("Not found"));
        
        _dishes.Remove(dish);
        return Task.FromResult(ResponseData<Dish>.Success(dish));
    }

    public Task<ResponseData<Dish>> CreateProductAsync(Dish product, IFormFile? formFile)
    {
        return Task.FromResult(ResponseData<Dish>.Success(product));
    }
}
