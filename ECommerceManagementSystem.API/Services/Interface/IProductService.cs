
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.DTOs.Product;
namespace ECommerceManagementSystem.API.Services.Interface;

public interface IProductService
{
    Task<IEnumerable<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task<Product> CreateProductAsync(Product product);
    Task<Product?> UpdateProductAsync(int id, Product product);
    Task<bool> DeleteProductAsync(int id);
    Task<(IReadOnlyList<Product> Products, int TotalCount)>
    SearchProductsAsync(ProductSearchRequest request);
}
