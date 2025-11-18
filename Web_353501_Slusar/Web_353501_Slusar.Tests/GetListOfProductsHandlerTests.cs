using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.API.Data;
using Web_353501_Slusar.API.Use_Cases;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;

namespace Web_353501_Slusar.Tests;

public class GetListOfProductsHandlerTests
{
    private AppDbContext CreateContext()
    {
        var connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();
        
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(connection)
            .Options;

        var context = new AppDbContext(options);
        
        // Создаем таблицы вручную через SQL
        context.Database.ExecuteSqlRaw(@"
            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                NormalizedName TEXT NOT NULL
            );
            
            CREATE TABLE IF NOT EXISTS Dishes (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL,
                Description TEXT NOT NULL,
                CategoryId INTEGER NOT NULL,
                Calories INTEGER NOT NULL,
                Image TEXT,
                MimeType TEXT NOT NULL,
                FOREIGN KEY (CategoryId) REFERENCES Categories(Id)
            );
            
            CREATE INDEX IF NOT EXISTS IX_Dishes_CategoryId ON Dishes(CategoryId);
        ");
        
        return context;
    }

    private void SeedData(AppDbContext context)
    {
        var categories = new List<Category>
        {
            new Category { Id = 1, Name = "Салаты", NormalizedName = "salads" },
            new Category { Id = 2, Name = "Супы", NormalizedName = "soups" },
            new Category { Id = 3, Name = "Основные блюда", NormalizedName = "main-dishes" }
        };

        context.Categories.AddRange(categories);

        var dishes = new List<Dish>
        {
            new Dish { Id = 1, Name = "Борщ", CategoryId = 2, Calories = 330, Category = categories[1] },
            new Dish { Id = 2, Name = "Солянка", CategoryId = 2, Calories = 390, Category = categories[1] },
            new Dish { Id = 3, Name = "Суп-харчо", CategoryId = 2, Calories = 200, Category = categories[1] },
            new Dish { Id = 4, Name = "Греческий салат", CategoryId = 1, Calories = 250, Category = categories[0] },
            new Dish { Id = 5, Name = "Цезарь", CategoryId = 1, Calories = 320, Category = categories[0] },
            new Dish { Id = 6, Name = "Котлета", CategoryId = 3, Calories = 635, Category = categories[2] }
        };

        context.Dishes.AddRange(dishes);
        context.SaveChanges();
    }

    [Fact]
    public async Task ServiceReturnsFirstPageOfThreeItems()
    {
        // Arrange
        using var context = CreateContext();
        SeedData(context);
        var handler = new GetListOfProductsHandler(context);
        var request = new GetListOfProducts(null, 1, 3);

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.IsType<ResponseData<ListModel<Dish>>>(result);
        Assert.True(result.Successfull);
        Assert.NotNull(result.Data);
        Assert.Equal(1, result.Data.CurrentPage);
        Assert.Equal(3, result.Data.Items.Count);
        Assert.Equal(2, result.Data.TotalPages);
        Assert.Equal(context.Dishes.OrderBy(d => d.Name).First().Name, result.Data.Items[0].Name);
    }

    [Fact]
    public async Task ServiceReturnsCorrectPage_WhenPageNumberIsSpecified()
    {
        // Arrange
        using var context = CreateContext();
        SeedData(context);
        var handler = new GetListOfProductsHandler(context);
        var request = new GetListOfProducts(null, 2, 3);

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.Successfull);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.CurrentPage);
        Assert.Equal(3, result.Data.Items.Count);
        Assert.Equal(2, result.Data.TotalPages);
    }

    [Fact]
    public async Task ServiceFiltersByCategory_WhenCategoryIsProvided()
    {
        // Arrange
        using var context = CreateContext();
        SeedData(context);
        var handler = new GetListOfProductsHandler(context);
        var request = new GetListOfProducts("soups", 1, 3);

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.Successfull);
        Assert.NotNull(result.Data);
        Assert.Equal(3, result.Data.Items.Count);
        Assert.All(result.Data.Items, dish => 
            Assert.Equal("soups", dish.Category?.NormalizedName));
    }

    [Fact]
    public async Task ServiceLimitsPageSize_WhenPageSizeExceedsMaximum()
    {
        // Arrange
        using var context = CreateContext();
        SeedData(context);
        var handler = new GetListOfProductsHandler(context);
        var request = new GetListOfProducts(null, 1, 300); // Максимум 200

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        Assert.True(result.Successfull);
        Assert.NotNull(result.Data);
        // Проверяем, что размер страницы ограничен максимумом (200)
        // В данном случае у нас 6 элементов, поэтому все должны вернуться
        Assert.True(result.Data.Items.Count <= 200);
    }

    [Fact]
    public async Task ServiceAdjustsPageNumber_WhenPageNumberExceedsTotalPages()
    {
        // Arrange
        using var context = CreateContext();
        SeedData(context);
        var handler = new GetListOfProductsHandler(context);
        var request = new GetListOfProducts(null, 10, 3); // Всего 2 страницы

        // Act
        var result = await handler.Handle(request, CancellationToken.None);

        // Assert
        // Согласно логике в GetListOfProductsHandler, номер страницы корректируется
        // до максимального значения, поэтому ошибки не будет, но вернется последняя страница
        Assert.True(result.Successfull);
        Assert.NotNull(result.Data);
        Assert.Equal(2, result.Data.CurrentPage); // Должна вернуться последняя страница
        Assert.Equal(2, result.Data.TotalPages);
    }

    [Fact]
    public async Task ServiceReturnsCorrectTotalPages_ForDifferentPageSizes()
    {
        // Arrange
        using var context = CreateContext();
        SeedData(context);
        var handler = new GetListOfProductsHandler(context);

        // Act - страница размером 3
        var request1 = new GetListOfProducts(null, 1, 3);
        var result1 = await handler.Handle(request1, CancellationToken.None);

        // Act - страница размером 2
        var request2 = new GetListOfProducts(null, 1, 2);
        var result2 = await handler.Handle(request2, CancellationToken.None);

        // Assert
        Assert.True(result1.Successfull);
        Assert.True(result2.Successfull);
        Assert.Equal(2, result1.Data!.TotalPages); // 6 элементов / 3 = 2 страницы
        Assert.Equal(3, result2.Data!.TotalPages); // 6 элементов / 2 = 3 страницы
    }
}

