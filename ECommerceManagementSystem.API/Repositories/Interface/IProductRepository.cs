
using ECommerceManagementSystem.API.Entities;

namespace ECommerceManagementSystem.API.Repositories.Interface;

public interface IProductRepository
{
    Task<IEnumerable<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task AddAsync(Product product);
    Task UpdateAsync(Product product);
    Task DeleteAsync(Product product);
    Task<bool> SkuExistsAsync(string sku, int? excludeProductId = null);
}
