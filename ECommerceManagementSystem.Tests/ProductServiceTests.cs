
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Moq;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class ProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly Mock<ICategoryRepository> _categoryRepository = new();
    private readonly ProductService _service;

    public ProductServiceTests()
    {
        _service = new ProductService(
            _productRepository.Object,
            _categoryRepository.Object);
    }

    private static Product CreateValidProduct()
    {
        return new Product
        {
            ProductName = "Laptop",
            Description = "Test laptop",
            SKU = "LAP-001",
            Price = 50000,
            StockQuantity = 10,
            CategoryId = 1,
            IsActive = true
        };
    }

    [Fact]
    public async Task CreateProductAsync_ValidProduct_CreatesProduct()
    {
        _categoryRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });

        var product = CreateValidProduct();

        var result = await _service.CreateProductAsync(product);

        Assert.Equal("Laptop", result.ProductName);
        _productRepository.Verify(
            r => r.AddAsync(product), Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_InvalidPrice_ThrowsArgumentException()
    {
        var product = CreateValidProduct();
        product.Price = 0;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateProductAsync(product));

        _productRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_MissingCategory_ThrowsArgumentException()
    {
        _categoryRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Category?)null);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateProductAsync(CreateValidProduct()));

        _productRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_DuplicateSku_ThrowsInvalidOperationException()
    {
        _categoryRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });

        _productRepository
            .Setup(r => r.SkuExistsAsync("LAP-001", null))
            .ReturnsAsync(true);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CreateProductAsync(CreateValidProduct()));

        _productRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_EmptyProductName_ThrowsArgumentException()
    {
        var product = CreateValidProduct();
        product.ProductName = "";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateProductAsync(product));

        _productRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()), Times.Never);
    }
}

