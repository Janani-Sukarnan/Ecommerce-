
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

    Task<(IReadOnlyList<Product> Products, int TotalCount)> SearchAsync(
        string? searchTerm,
        int? categoryId,
        decimal? minPrice,
        decimal? maxPrice,
        string sortBy,
        bool sortAscending,
        int pageNumber,
        int pageSize);
}
