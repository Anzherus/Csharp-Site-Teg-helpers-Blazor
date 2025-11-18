using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.Domain.Entities;

namespace Web_353501_Slusar.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<Category> Categories => Set<Category>();
}
