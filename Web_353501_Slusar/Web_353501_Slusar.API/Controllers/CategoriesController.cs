using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.API.Data;
using Web_353501_Slusar.Domain.Entities;
using Web_353501_Slusar.Domain.Models;

namespace Web_353501_Slusar.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriesController : ControllerBase
{
    private readonly AppDbContext _context;

    public CategoriesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Categories — получить список категорий
    [HttpGet]
    public async Task<ActionResult<ResponseData<IEnumerable<Category>>>> GetCategories()
    {
        try
        {
            var categories = await _context.Categories.ToListAsync();
            return Ok(ResponseData<IEnumerable<Category>>.Success(categories));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<IEnumerable<Category>>.Error($"Error retrieving categories: {ex.Message}"));
        }
    }

    // GET: api/Categories/5 — получить категорию по идентификатору
    [HttpGet("{id}")]
    public async Task<ActionResult<ResponseData<Category>>> GetCategory(int id)
    {
        try
        {
            var category = await _context.Categories.FindAsync(id);

            if (category == null)
            {
                return NotFound(ResponseData<Category>.Error("Category not found"));
            }

            return Ok(ResponseData<Category>.Success(category));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<Category>.Error($"Error retrieving category: {ex.Message}"));
        }
    }

    // POST: api/Categories — создать категорию
    [HttpPost]
    public async Task<ActionResult<ResponseData<Category>>> PostCategory(Category category)
    {
        try
        {
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetCategory", new { id = category.Id }, ResponseData<Category>.Success(category));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<Category>.Error($"Error creating category: {ex.Message}"));
        }
    }

    // PUT: api/Categories/5 — обновить категорию
    [HttpPut("{id}")]
    public async Task<ActionResult<ResponseData<Category>>> PutCategory(int id, Category category)
    {
        try
        {
            if (id != category.Id)
            {
                return BadRequest(ResponseData<Category>.Error("ID mismatch"));
            }

            _context.Entry(category).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CategoryExists(id))
                {
                    return NotFound(ResponseData<Category>.Error("Category not found"));
                }
                else
                {
                    throw;
                }
            }

            return Ok(ResponseData<Category>.Success(category));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<Category>.Error($"Error updating category: {ex.Message}"));
        }
    }

    // DELETE: api/Categories/5 — удалить категорию
    [HttpDelete("{id}")]
    public async Task<ActionResult<ResponseData<Category>>> DeleteCategory(int id)
    {
        try
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(ResponseData<Category>.Error("Category not found"));
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(ResponseData<Category>.Success(category));
        }
        catch (Exception ex)
        {
            return BadRequest(ResponseData<Category>.Error($"Error deleting category: {ex.Message}"));
        }
    }

    private bool CategoryExists(int id)
    {
        return _context.Categories.Any(e => e.Id == id);
    }
}
