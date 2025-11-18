using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.API.Data;
using Web_353501_Slusar.API.Use_Cases;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;
using MediatR;
using System.Text.Json;

namespace Web_353501_Slusar.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Policy = "admin")]
public class DishController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly IMediator _mediator;

    public DishController(AppDbContext context, IMediator mediator)
    {
        _context = context;
        _mediator = mediator;
    }

    // GET: api/dish — получить список блюд с фильтром и пагинацией
    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<ResponseData<ListModel<Dish>>>> GetDishes(
        [FromQuery] string? category,
        [FromQuery] int pageNo = 1,
        [FromQuery] int pageSize = 3)
    {
        var query = _context.Dishes.Include(d => d.Category).AsQueryable();
        
        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(d => d.Category != null && d.Category.NormalizedName == category);
        }

        var totalCount = await query.CountAsync();
        var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
        pageNo = Math.Clamp(pageNo, 1, totalPages);

        var items = await query
            .Skip((pageNo - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var model = new ListModel<Dish>
        {
            Items = items,
            CurrentPage = pageNo,
            TotalPages = totalPages
        };

        return Ok(ResponseData<ListModel<Dish>>.Success(model));
    }

    // GET: api/dish/5 — получить одно блюдо по идентификатору
    [HttpGet("{id}")]
    [AllowAnonymous]
    public async Task<ActionResult<ResponseData<Dish>>> GetDish(int id)
    {
        var dish = await _context.Dishes.Include(d => d.Category).FirstOrDefaultAsync(d => d.Id == id);
        if (dish == null)
        {
            return NotFound(ResponseData<Dish>.Error("Dish not found"));
        }
        return Ok(ResponseData<Dish>.Success(dish));
    }

    // POST: api/dish — создание блюда (multipart/form-data)
    [HttpPost]
    public async Task<ActionResult<ResponseData<Dish>>> CreateDish([FromForm] string dish, [FromForm] IFormFile? file)
    {
        try
        {
            var newDish = JsonSerializer.Deserialize<Dish>(dish);
            if (newDish == null)
            {
                return BadRequest(ResponseData<Dish>.Error("Invalid dish data"));
            }

            if (file != null)
            {
                newDish.Image = await _mediator.Send(new SaveImage(file));
            }
            else
            {
                newDish.Image = "Images/noimage.jpg";
            }

            _context.Dishes.Add(newDish);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetDish), new { id = newDish.Id }, ResponseData<Dish>.Success(newDish));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<Dish>.Error($"Error creating dish: {ex.Message}"));
        }
    }

    // PUT: api/dish/5
    [HttpPut("{id}")]
    public async Task<ActionResult<ResponseData<Dish>>> UpdateDish(int id, [FromForm] string dish, [FromForm] IFormFile? file)
    {
        try
        {
            var existingDish = await _context.Dishes.FindAsync(id);
            if (existingDish == null)
            {
                return NotFound(ResponseData<Dish>.Error("Dish not found"));
            }

            var updatedDish = JsonSerializer.Deserialize<Dish>(dish);
            if (updatedDish == null)
            {
                return BadRequest(ResponseData<Dish>.Error("Invalid dish data"));
            }

            // Обновление свойств блюда
            existingDish.Name = updatedDish.Name;
            existingDish.Description = updatedDish.Description;
            existingDish.Calories = updatedDish.Calories;
            existingDish.CategoryId = updatedDish.CategoryId;

            if (file != null)
            {
                // Удаление старого изображения, если оно существует
                if (!string.IsNullOrEmpty(existingDish.Image) && existingDish.Image != "Images/noimage.jpg")
                {
                    var oldImagePath = Path.Combine("wwwroot", existingDish.Image);
                    if (System.IO.File.Exists(oldImagePath))
                    {
                        System.IO.File.Delete(oldImagePath);
                    }
                }
                existingDish.Image = await _mediator.Send(new SaveImage(file));
            }

            await _context.SaveChangesAsync();
            return Ok(ResponseData<Dish>.Success(existingDish));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<Dish>.Error($"Error updating dish: {ex.Message}"));
        }
    }

    // DELETE: api/dish/5 — удаление блюда
    [HttpDelete("{id}")]
    public async Task<ActionResult<ResponseData<Dish>>> DeleteDish(int id)
    {
        try
        {
            var dish = await _context.Dishes.FindAsync(id);
            if (dish == null)
            {
                return NotFound(ResponseData<Dish>.Error("Dish not found"));
            }

            // Удаление файла изображения, если он существует
            if (!string.IsNullOrEmpty(dish.Image) && dish.Image != "Images/noimage.jpg")
            {
                var imagePath = Path.Combine("wwwroot", dish.Image);
                if (System.IO.File.Exists(imagePath))
                {
                    System.IO.File.Delete(imagePath);
                }
            }

            _context.Dishes.Remove(dish);
            await _context.SaveChangesAsync();
            return Ok(ResponseData<Dish>.Success(dish));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<Dish>.Error($"Error deleting dish: {ex.Message}"));
        }
    }

    // POST: api/dish/update-images — массовое обновление путей изображений
    [HttpPost("update-images")]
    public async Task<ActionResult<ResponseData<object>>> UpdateDishImages()
    {
        try
        {
            // Соответствие названий блюд файлам изображений
            var imageMapping = new Dictionary<string, string>
            {
                { "Борщ", "images/borsh.jpg" },
                { "Брускетта", "images/bruschetta.jpg" },
                { "Греческий", "images/greek-salad.jpg" },
                { "Кола", "images/cola.jpg" },
                { "Котлета пожарская", "images/pozharskaya-cutlet.jpg" },
                { "Кофе", "images/coffee.jpg" },
                { "Мороженое", "images/ice-cream.jpg" },
                { "Начос", "images/nachos.jpg" },
                { "Оливье", "images/olivier-salad.jpg" },
                { "Паста Болоньезе", "images/pasta-bolognese.jpg" },
                { "Пицца", "images/pizza.jpg" },
                { "Солянка", "images/solyanka.jpg" },
                { "Суп-харчо", "images/soup-kharcho.jpg" },
                { "Сырные палочки", "images/cheese-sticks.jpg" },
                { "Тирамису", "images/tiramisu.jpg" },
                { "Цезарь", "images/caesar-salad.jpg" },
                { "Чай", "images/tea.jpg" },
                { "Чизкейк", "images/cheesecake.jpg" }
            };

            var dishes = await _context.Dishes.ToListAsync();
            var updatedCount = 0;
            
            foreach (var dish in dishes)
            {
                if (imageMapping.ContainsKey(dish.Name))
                {
                    dish.Image = imageMapping[dish.Name];
                    updatedCount++;
                }
                else
                {
                    dish.Image = "images/noimage.jpg";
                }
            }

            await _context.SaveChangesAsync();
            
            return Ok(ResponseData<object>.Success(new { 
                message = "Images updated successfully!", 
                updatedCount = updatedCount,
                totalDishes = dishes.Count 
            }));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<object>.Error($"Error updating images: {ex.Message}"));
        }
    }
}
