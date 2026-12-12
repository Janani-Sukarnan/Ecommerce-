
using ECommerceManagementSystem.API.DTOs.Product;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Microsoft.Extensions.Logging.Abstractions;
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
            _categoryRepository.Object,
            NullLogger<ProductService>.Instance);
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
            r => r.AddAsync(product),
            Times.Once);
    }

    [Fact]
    public async Task CreateProductAsync_InvalidPrice_ThrowsArgumentException()
    {
        var product = CreateValidProduct();
        product.Price = 0;

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateProductAsync(product));

        _productRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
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
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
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
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task CreateProductAsync_EmptyProductName_ThrowsArgumentException()
    {
        var product = CreateValidProduct();
        product.ProductName = "";

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.CreateProductAsync(product));

        _productRepository.Verify(
            r => r.AddAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task SearchProductsAsync_ValidRequest_ReturnsProductsAndCount()
    {
        var products = new List<Product>
        {
            new()
            {
                ProductId = 1,
                ProductName = "Laptop",
                SKU = "LAP-001",
                Price = 50000,
                CategoryId = 1
            },
            new()
            {
                ProductId = 2,
                ProductName = "Mouse",
                SKU = "MOU-001",
                Price = 500,
                CategoryId = 1
            }
        };

        _productRepository
            .Setup(r => r.SearchAsync(
                "Laptop",
                1,
                100,
                60000,
                "price",
                false,
                1,
                5))
            .ReturnsAsync(((IReadOnlyList<Product>)products, 2));

        var request = new ProductSearchRequest
        {
            SearchTerm = "Laptop",
            CategoryId = 1,
            MinPrice = 100,
            MaxPrice = 60000,
            SortBy = "price",
            SortDirection = "desc",
            PageNumber = 1,
            PageSize = 5
        };

        var result = await _service.SearchProductsAsync(request);

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Products.Count);
        Assert.Equal("Laptop", result.Products[0].ProductName);

        _productRepository.Verify(
            r => r.SearchAsync(
                "Laptop",
                1,
                100,
                60000,
                "price",
                false,
                1,
                5),
            Times.Once);
    }

    [Fact]
    public async Task SearchProductsAsync_MinPriceGreaterThanMaxPrice_ThrowsArgumentException()
    {
        var request = new ProductSearchRequest
        {
            MinPrice = 1000,
            MaxPrice = 100
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(request));

        _productRepository.Verify(
            r => r.SearchAsync(
                It.IsAny<string?>(),
                It.IsAny<int?>(),
                It.IsAny<decimal?>(),
                It.IsAny<decimal?>(),
                It.IsAny<string>(),
                It.IsAny<bool>(),
                It.IsAny<int>(),
                It.IsAny<int>()),
            Times.Never);
    }

    [Theory]
    [InlineData("rating")]
    [InlineData("date")]
    [InlineData("")]
    public async Task SearchProductsAsync_InvalidSortBy_ThrowsArgumentException(
        string sortBy)
    {
        var request = new ProductSearchRequest
        {
            SortBy = sortBy
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(request));
    }

    [Theory]
    [InlineData("up")]
    [InlineData("down")]
    [InlineData("")]
    public async Task SearchProductsAsync_InvalidSortDirection_ThrowsArgumentException(
        string direction)
    {
        var request = new ProductSearchRequest
        {
            SortDirection = direction
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(request));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public async Task SearchProductsAsync_InvalidPageNumber_ThrowsArgumentException(
        int pageNumber)
    {
        var request = new ProductSearchRequest
        {
            PageNumber = pageNumber
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(request));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(101)]
    public async Task SearchProductsAsync_InvalidPageSize_ThrowsArgumentException(
        int pageSize)
    {
        var request = new ProductSearchRequest
        {
            PageSize = pageSize
        };

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.SearchProductsAsync(request));
    }

    [Fact]
    public async Task UpdateProductAsync_ValidProduct_UpdatesProduct()
    {
        var existingProduct = CreateValidProduct();
        existingProduct.ProductId = 1;

        _productRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingProduct);

        _categoryRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Category
            {
                CategoryId = 1,
                CategoryName = "Electronics"
            });

        _productRepository
            .Setup(r => r.SkuExistsAsync("LAP-001", 1))
            .ReturnsAsync(false);

        var updatedProduct = CreateValidProduct();
        updatedProduct.ProductName = "Updated Laptop";
        updatedProduct.Price = 60000;

        var result = await _service.UpdateProductAsync(
            1,
            updatedProduct);

        Assert.NotNull(result);
        Assert.Equal("Updated Laptop", result.ProductName);
        Assert.Equal(60000, result.Price);

        _productRepository.Verify(
            r => r.UpdateAsync(existingProduct),
            Times.Once);
    }

    [Fact]
    public async Task UpdateProductAsync_ProductDoesNotExist_ReturnsNull()
    {
        _productRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var result = await _service.UpdateProductAsync(
            99,
            CreateValidProduct());

        Assert.Null(result);

        _productRepository.Verify(
            r => r.UpdateAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateProductAsync_MissingCategory_ThrowsArgumentException()
    {
        _productRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(CreateValidProduct());

        _categoryRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync((Category?)null);

        await Assert.ThrowsAsync<ArgumentException>(
            () => _service.UpdateProductAsync(
                1,
                CreateValidProduct()));

        _productRepository.Verify(
            r => r.UpdateAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteProductAsync_ExistingProduct_DeactivatesProduct()
    {
        // Arrange
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Test Product",
            SKU = "TEST-001",
            Price = 100m,
            StockQuantity = 10,
            IsActive = true
        };

        _productRepository
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(product);

        _productRepository
            .Setup(r => r.UpdateAsync(It.IsAny<Product>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _service.DeleteProductAsync(1);

        // Assert
        Assert.True(result);
        Assert.False(product.IsActive);

        _productRepository.Verify(
            r => r.GetByIdAsync(1),
            Times.Once);

        _productRepository.Verify(
            r => r.UpdateAsync(
                It.Is<Product>(p => p.ProductId == 1 && !p.IsActive)),
            Times.Once);

        _productRepository.Verify(
            r => r.DeleteAsync(It.IsAny<Product>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteProductAsync_ProductDoesNotExist_ReturnsFalse()
    {
        _productRepository
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Product?)null);

        var result = await _service.DeleteProductAsync(99);

        Assert.False(result);

        _productRepository.Verify(
            r => r.DeleteAsync(It.IsAny<Product>()),
            Times.Never);

        _productRepository.Verify(
            r => r.UpdateAsync(It.IsAny<Product>()),
            Times.Never);
    }
}
