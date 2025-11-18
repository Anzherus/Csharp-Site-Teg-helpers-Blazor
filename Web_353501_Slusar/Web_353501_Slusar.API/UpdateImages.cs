using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.API.Data;
using Web_353501_Slusar.Domain.Entities;

namespace Web_353501_Slusar.API;

public class UpdateImages
{
    public static async Task UpdateDishImages()
    {
        var connectionString = "Data Source=app.db";
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connectionString)
            .Options;

        using var context = new AppDbContext(options);

        // Маппинг названий блюд к файлам изображений
        var imageMapping = new Dictionary<string, string>
        {
            { "Борщ", "Images/borsh.jpg" },
            { "Брускетта", "Images/bruschetta.jpg" },
            { "Греческий салат", "Images/greek-salad.jpg" },
            { "Кола", "Images/cola.jpg" },
            { "Пожарские котлеты", "Images/pozharskaya-cutlet.jpg" },
            { "Кофе", "Images/coffee.jpg" },
            { "Мороженое", "Images/ice-cream.jpg" },
            { "Начос", "Images/nachos.jpg" },
            { "Оливье", "Images/olivier-salad.jpg" },
            { "Паста болоньезе", "Images/pasta-bolognese.jpg" },
            { "Пицца", "Images/pizza.jpg" },
            { "Солянка", "Images/solyanka.jpg" },
            { "Суп-харчо", "Images/soup-kharcho.jpg" },
            { "Сырные палочки", "Images/cheese-sticks.jpg" },
            { "Тирамису", "Images/tiramisu.jpg" },
            { "Цезарь", "Images/caesar-salad.jpg" },
            { "Чай", "Images/tea.jpg" },
            { "Чизкейк", "Images/cheesecake.jpg" }
        };

        var dishes = await context.Dishes.ToListAsync();
        
        foreach (var dish in dishes)
        {
            if (imageMapping.ContainsKey(dish.Name))
            {
                dish.Image = imageMapping[dish.Name];
                Console.WriteLine($"Updated {dish.Name} -> {dish.Image}");
            }
            else
            {
                dish.Image = "Images/noimage.jpg";
                Console.WriteLine($"Set default image for {dish.Name}");
            }
        }

        await context.SaveChangesAsync();
        Console.WriteLine("All images updated successfully!");
    }
}
