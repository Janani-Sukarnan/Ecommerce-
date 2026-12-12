
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;
using ECommerceManagementSystem.API.DTOs.Product;
using Microsoft.Extensions.Logging;

namespace ECommerceManagementSystem.API.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<ProductService> _logger;

    public ProductService(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        ILogger<ProductService> logger)
    {
        _productRepository = productRepository;
        _categoryRepository = categoryRepository;
        _logger = logger;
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
        {
            _logger.LogWarning(
                "Product creation rejected because the SKU already exists.");

            throw new InvalidOperationException(
                "A product with this SKU already exists.");
        }

        await _productRepository.AddAsync(product);

        _logger.LogInformation(
            "Product created successfully. ProductId: {ProductId}, CategoryId: {CategoryId}",
            product.ProductId,
            product.CategoryId);

        return product;
    }

    public async Task<Product?> UpdateProductAsync(int id, Product product)
    {
        ValidateProduct(product);

        var existingProduct = await _productRepository.GetByIdAsync(id);

        if (existingProduct is null)
        {
            _logger.LogWarning(
                "Product update failed because product {ProductId} was not found.",
                id);

            return null;
        }

        var category = await _categoryRepository.GetByIdAsync(product.CategoryId);

        if (category is null)
            throw new ArgumentException("The specified category does not exist.");

        if (await _productRepository.SkuExistsAsync(product.SKU, id))
        {
            _logger.LogWarning(
                "Product update rejected because the SKU already exists. ProductId: {ProductId}",
                id);

            throw new InvalidOperationException(
                "A product with this SKU already exists.");
        }

        existingProduct.CategoryId = product.CategoryId;
        existingProduct.ProductName = product.ProductName;
        existingProduct.Description = product.Description;
        existingProduct.SKU = product.SKU;
        existingProduct.Price = product.Price;
        existingProduct.StockQuantity = product.StockQuantity;
        existingProduct.IsActive = product.IsActive;

        await _productRepository.UpdateAsync(existingProduct);

        _logger.LogInformation(
            "Product updated successfully. ProductId: {ProductId}",
            id);

        return existingProduct;
    }


    public async Task<bool> DeleteProductAsync(int id)
    {
        var product = await _productRepository.GetByIdAsync(id);

        if (product is null)
        {
            _logger.LogWarning(
                "Product deactivation failed because product {ProductId} was not found.",
                id);

            return false;
        }

        if (!product.IsActive)
        {
            _logger.LogWarning(
                "Product {ProductId} is already inactive.",
                id);

            return true;
        }

        // Soft delete: preserve inventory and order history.
        product.IsActive = false;

        await _productRepository.UpdateAsync(product);

        _logger.LogInformation(
            "Product deactivated successfully. ProductId: {ProductId}",
            id);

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

    public async Task<(IReadOnlyList<Product> Products, int TotalCount)>
        SearchProductsAsync(ProductSearchRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.MinPrice.HasValue &&
            request.MaxPrice.HasValue &&
            request.MinPrice.Value > request.MaxPrice.Value)
        {
            throw new ArgumentException(
                "Minimum price cannot be greater than maximum price.");
        }

        var sortBy = request.SortBy.Trim().ToLowerInvariant();

        if (sortBy is not ("name" or "price"))
        {
            throw new ArgumentException(
                "SortBy must be either 'name' or 'price'.");
        }

        var sortDirection =
            request.SortDirection.Trim().ToLowerInvariant();

        if (sortDirection is not ("asc" or "desc"))
        {
            throw new ArgumentException(
                "SortDirection must be either 'asc' or 'desc'.");
        }

        if (request.PageNumber < 1)
        {
            throw new ArgumentException(
                "Page number must be at least 1.");
        }

        if (request.PageSize < 1 || request.PageSize > 100)
        {
            throw new ArgumentException(
                "Page size must be between 1 and 100.");
        }

        return await _productRepository.SearchAsync(
            request.SearchTerm,
            request.CategoryId,
            request.MinPrice,
            request.MaxPrice,
            sortBy,
            sortDirection == "asc",
            request.PageNumber,
            request.PageSize);
    }
}
