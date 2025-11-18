using Microsoft.EntityFrameworkCore;
using Web_353501_Slusar.UI.Models;

namespace Web_353501_Slusar.UI.Data
{
	public class AppDbContext : DbContext
	{
		public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

		public DbSet<Submission> Submissions => Set<Submission>();
	}
}
