using Microsoft.EntityFrameworkCore;
using RedisExampleApp.API.Context;
using RedisExampleApp.API.Models;

namespace RedisExampleApp.API.Repositories
{
  public class ProductRepository : IProductRepository
  {
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext)
    {
      _dbContext = dbContext;
    }

    public async Task<Product> CreateAsync(Product product)
    {
      await _dbContext.Products.AddAsync(product);
      await _dbContext.SaveChangesAsync();
      return product;
    }

    public async Task<List<Product>> GetAsync()
    {
      return await _dbContext.Products.ToListAsync();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
      return await _dbContext.Products.FindAsync(id);
    }
  }
}
