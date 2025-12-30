using Microsoft.EntityFrameworkCore;
using RedisExampleApp.API.Models;

namespace RedisExampleApp.API.Context
{
  public class AppDbContext : DbContext
  {
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Product> Products { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
      modelBuilder.Entity<Product>().HasData(
        new Product { Id = 1, Name = "Kalem 1", Price = 100 },
        new Product { Id = 2, Name = "Kalem 2", Price = 110 },
        new Product { Id = 3, Name = "Kalem 3", Price = 120 }
      );

      base.OnModelCreating(modelBuilder);
    }
  }
}
