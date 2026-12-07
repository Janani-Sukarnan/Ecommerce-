
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;

namespace ECommerceManagementSystem.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
    }

    public Task<IEnumerable<Product>> GetAllProductsAsync()
    {
        return _productRepository.GetAllAsync();
    }

    public Task<Product?> GetProductByIdAsync(int id)
    {
        return _productRepository.GetByIdAsync(id);
    }

    public async Task<Product> CreateProductAsync(Product product)
    {
        ValidateProduct(product);

        var category = await _categoryRepository.GetByIdAsync(product.CategoryId);

        if (category is null)
            throw new ArgumentException("The specified category does not exist.");

        if (await _productRepository.SkuExistsAsync(product.SKU))
            throw new InvalidOperationException("A product with this SKU already exists.");

        await _productRepository.AddAsync(product);
        return product;
    }

    public async Task<Product?> UpdateProductAsync(int id, Product product)
    {
        ValidateProduct(product);

        var existingProduct = await _productRepository.GetByIdAsync(id);

        if (existingProduct is null)
            return null;

        var category = await _categoryRepository.GetByIdAsync(product.CategoryId);

        if (category is null)
            throw new ArgumentException("The specified category does not exist.");

        if (await _productRepository.SkuExistsAsync(product.SKU, id))
            throw new InvalidOperationException("A product with this SKU already exists.");

        existingProduct.CategoryId = product.CategoryId;
        existingProduct.ProductName = product.ProductName;
        existingProduct.Description = product.Description;
        existingProduct.SKU = product.SKU;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.IsActive = product.IsActive;

        await _productRepository.UpdateAsync(existingProduct);
        return existingProduct;
    }

    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product is null)
            return false;

        await _productRepository.DeleteAsync(product);
        return true;
    }

    private static void ValidateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.ProductName))
            throw new ArgumentException("Product name is required.");

        if (string.IsNullOrWhiteSpace(product.SKU))
            throw new ArgumentException("SKU is required.");

        if (product.Price <= 0)
            throw new ArgumentException("Product price must be greater than zero.");

        if (product.StockQuantity < 0)
            throw new ArgumentException("Stock quantity cannot be negative.");
    }
}
