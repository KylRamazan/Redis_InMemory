using RedisExampleApp.API.Models;
using RedisExampleApp.Cache;
using StackExchange.Redis;
using System.Text.Json;

namespace RedisExampleApp.API.Repositories
{
  public class ProductRepositoryWithCacheDecorator : IProductRepository
  {
    private readonly IProductRepository _productRepository;
    private readonly RedisService _redisService;
    private readonly IDatabase _cacheRepository;
    private const string productKey = "productCaches";

    public ProductRepositoryWithCacheDecorator(IProductRepository productRepository, RedisService redisService)
    {
      _productRepository = productRepository;
      _redisService = redisService;
      _cacheRepository = redisService.GetDb(1);
    }

    public async Task<Product?> CreateAsync(Product product)
    {
      Product? newProduct = await _productRepository.CreateAsync(product);

      if (await _cacheRepository.KeyExistsAsync(productKey) && newProduct != null)
        await _cacheRepository.HashSetAsync(productKey, newProduct.Id, JsonSerializer.Serialize(newProduct));

      return newProduct;
    }

    public async Task<List<Product>> GetAsync()
    {
      if (!await _cacheRepository.KeyExistsAsync(productKey)) 
        return await LoadToCacheFromDbAsync();

      List<Product> products = new List<Product>();
      var cacheProducts = await _cacheRepository.HashGetAllAsync(productKey);

      foreach (var item in cacheProducts.ToList())
      {
        Product? product = JsonSerializer.Deserialize<Product>(item.Value.ToString());
        
        if(product != null)
          products.Add(product);
      }
      
      return products;
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
      if (await _cacheRepository.KeyExistsAsync(productKey))
      {
        var product = await _cacheRepository.HashGetAsync(productKey, id);
        return product.HasValue ? JsonSerializer.Deserialize<Product>(product) : null;
      }

      List<Product> products = await LoadToCacheFromDbAsync();

      return products.FirstOrDefault(x => x.Id == id);
    }

    private async Task<List<Product>> LoadToCacheFromDbAsync()
    {
      List<Product> products = await _productRepository.GetAsync();
      products.ForEach(x =>
      {
        _cacheRepository.HashSetAsync(productKey, x.Id, JsonSerializer.Serialize(x));
      });

      return products;
    }
  }
}
