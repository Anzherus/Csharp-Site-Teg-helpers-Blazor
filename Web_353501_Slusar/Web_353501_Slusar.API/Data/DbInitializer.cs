using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.Domain.Entities;

namespace Web_353501_Slusar.API.Data;

public static class DbInitializer
{
    public static async Task SeedData(WebApplication app)
    {
        // Получение контекста БД
        using var scope = app.Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        
        // Выполнение миграций
        await context.Database.MigrateAsync();
        
        // Проверяем, есть ли уже данные
        if (context.Categories.Any())
            return;
            
        // Получаем URL API из конфигурации
        var apiUrl = app.Configuration["ApiUrl"] ?? "https://localhost:7002";
        
        // Создаем категории
        var categories = new List<Category>
        {
            new Category { Name = "Стартеры", NormalizedName = "starters" },
            new Category { Name = "Салаты", NormalizedName = "salads" },
            new Category { Name = "Супы", NormalizedName = "soups" },
            new Category { Name = "Основные блюда", NormalizedName = "main-dishes" },
            new Category { Name = "Напитки", NormalizedName = "drinks" },
            new Category { Name = "Десерты", NormalizedName = "desserts" }
        };
        
        context.Categories.AddRange(categories);
        await context.SaveChangesAsync();
        
        // Создаем блюда
        var dishes = new List<Dish>
        {
            // soups (3)
            new Dish { Name = "Суп-харчо", Description = "Очень вкусный, оценён критиками", Calories = 200, Image = $"{apiUrl}/Images/soup-kharcho.jpg", CategoryId = categories.Find(c => c.NormalizedName == "soups")!.Id },
            new Dish { Name = "Борщ", Description = "Много и вкусно", Calories = 330, Image = $"{apiUrl}/Images/borsh.jpg", CategoryId = categories.Find(c => c.NormalizedName == "soups")!.Id },
            new Dish { Name = "Солянка", Description = "Мясная сборная", Calories = 390, Image = $"{apiUrl}/Images/solyanka.jpg", CategoryId = categories.Find(c => c.NormalizedName == "soups")!.Id },

            // main-dishes (3)
            new Dish { Name = "Котлета пожарская", Description = "котлетка с пюрэшкой", Calories = 635, Image = $"{apiUrl}/Images/pozharskaya-cutlet.jpg", CategoryId = categories.Find(c => c.NormalizedName == "main-dishes")!.Id },
            new Dish { Name = "Пицца", Description = "Сделано итальянскими профи", Calories = 540, Image = $"{apiUrl}/Images/pizza.jpg", CategoryId = categories.Find(c => c.NormalizedName == "main-dishes")!.Id },
            new Dish { Name = "Паста Болоньезе", Description = "Классическая", Calories = 520, Image = $"{apiUrl}/Images/pasta-bolognese.jpg", CategoryId = categories.Find(c => c.NormalizedName == "main-dishes")!.Id },

            // drinks (3)
            new Dish { Name = "Кола", Description = "0.5л", Calories = 210, Image = $"{apiUrl}/Images/cola.jpg", CategoryId = categories.Find(c => c.NormalizedName == "drinks")!.Id },
            new Dish { Name = "Чай", Description = "Зелёный", Calories = 1, Image = $"{apiUrl}/Images/tea.jpg", CategoryId = categories.Find(c => c.NormalizedName == "drinks")!.Id },
            new Dish { Name = "Кофе", Description = "Американо", Calories = 5, Image = $"{apiUrl}/Images/coffee.jpg", CategoryId = categories.Find(c => c.NormalizedName == "drinks")!.Id },

            // starters (3)
            new Dish { Name = "Брускетта", Description = "С томатами", Calories = 180, Image = $"{apiUrl}/Images/bruschetta.jpg", CategoryId = categories.Find(c => c.NormalizedName == "starters")!.Id },
            new Dish { Name = "Начос", Description = "С соусом", Calories = 320, Image = $"{apiUrl}/Images/nachos.jpg", CategoryId = categories.Find(c => c.NormalizedName == "starters")!.Id },
            new Dish { Name = "Сырные палочки", Description = "Жареные", Calories = 410, Image = $"{apiUrl}/Images/cheese-sticks.jpg", CategoryId = categories.Find(c => c.NormalizedName == "starters")!.Id },

            // salads (3)
            new Dish { Name = "Цезарь", Description = "С курицей", Calories = 360, Image = $"{apiUrl}/Images/caesar-salad.jpg", CategoryId = categories.Find(c => c.NormalizedName == "salads")!.Id },
            new Dish { Name = "Греческий", Description = "Овощной", Calories = 270, Image = $"{apiUrl}/Images/greek-salad.jpg", CategoryId = categories.Find(c => c.NormalizedName == "salads")!.Id },
            new Dish { Name = "Оливье", Description = "Классический", Calories = 420, Image = $"{apiUrl}/Images/olivier-salad.jpg", CategoryId = categories.Find(c => c.NormalizedName == "salads")!.Id },

            // desserts (3)
            new Dish { Name = "Чизкейк", Description = "Топ", Calories = 440, Image = $"{apiUrl}/Images/cheesecake.jpg", CategoryId = categories.Find(c => c.NormalizedName == "desserts")!.Id },
            new Dish { Name = "Тирамису", Description = "Кофейный", Calories = 480, Image = $"{apiUrl}/Images/tiramisu.jpg", CategoryId = categories.Find(c => c.NormalizedName == "desserts")!.Id },
            new Dish { Name = "Мороженое", Description = "На выбор", Calories = 210, Image = $"{apiUrl}/Images/ice-cream.jpg", CategoryId = categories.Find(c => c.NormalizedName == "desserts")!.Id },
        };
        
        context.Dishes.AddRange(dishes);
        await context.SaveChangesAsync();
    }
}
