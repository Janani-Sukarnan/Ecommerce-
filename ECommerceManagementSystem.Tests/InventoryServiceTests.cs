using ECommerceManagementSystem.API.DTOs.Inventory;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class InventoryServiceTests
{
    private readonly Mock<IInventoryRepository> _repository = new();
    private readonly Mock<IDbContextTransaction> _transaction = new();

    private InventoryService CreateService()
    {
        return new InventoryService(
            _repository.Object,
            NullLogger<InventoryService>.Instance);
    }

    private static Inventory CreateInventory(
        int stock = 20,
        int reorderLevel = 10)
    {
        return new Inventory
        {
            InventoryId = 1,
            ProductId = 5,
            AvailableStock = stock,
            ReorderLevel = reorderLevel,
            LastUpdated = DateTime.UtcNow,
            Product = new Product
            {
                ProductId = 5,
                ProductName = "Wireless Mouse",
                SKU = "WM-001",
                StockQuantity = stock
            }
        };
    }

    [Fact]
    public async Task GetAllAsync_ReturnsMappedInventory()
    {
        var inventory = CreateInventory();

        _repository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Inventory> { inventory });

        var result = await CreateService().GetAllAsync();

        Assert.Single(result);
        Assert.Equal(1, result[0].InventoryId);
        Assert.Equal(5, result[0].ProductId);
        Assert.Equal("Wireless Mouse", result[0].ProductName);
        Assert.Equal("WM-001", result[0].SKU);
        Assert.Equal(20, result[0].AvailableStock);
        Assert.False(result[0].IsLowStock);
        Assert.False(result[0].IsOutOfStock);
    }

    [Fact]
    public async Task GetLowStockAsync_ReturnsOnlyLowStockItems()
    {
        var inventory = new List<Inventory>
        {
            CreateInventory(stock: 5),
            CreateInventory(stock: 20),
            CreateInventory(stock: 0)
        };

        _repository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(inventory);

        var result = await CreateService().GetLowStockAsync();

        Assert.Single(result);
        Assert.Equal(5, result[0].AvailableStock);
        Assert.True(result[0].IsLowStock);
    }

    [Fact]
    public async Task GetOutOfStockAsync_ReturnsOnlyZeroStockItems()
    {
        var inventory = new List<Inventory>
        {
            CreateInventory(stock: 0),
            CreateInventory(stock: 5),
            CreateInventory(stock: 20)
        };

        _repository
            .Setup(r => r.GetAllAsync())
            .ReturnsAsync(inventory);

        var result = await CreateService().GetOutOfStockAsync();

        Assert.Single(result);
        Assert.Equal(0, result[0].AvailableStock);
        Assert.True(result[0].IsOutOfStock);
    }

    [Fact]
    public async Task AdjustStockAsync_WithPositiveChange_UpdatesStockAndCommits()
    {
        var inventory = CreateInventory(stock: 20);

        _repository
            .Setup(r => r.BeginTransactionAsync())
            .ReturnsAsync(_transaction.Object);

        _repository
            .Setup(r => r.GetByProductIdAsync(5))
            .ReturnsAsync(inventory);

        var result = await CreateService().AdjustStockAsync(
            5, 5, "New stock received");

        Assert.Equal(25, inventory.AvailableStock);
        Assert.Equal(25, inventory.Product.StockQuantity);
        Assert.Equal(25, result.AvailableStock);

        _repository.Verify(r => r.SaveChangesAsync(), Times.Once);
        _transaction.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_WithNegativeChange_ReducesStock()
    {
        var inventory = CreateInventory(stock: 20);

        _repository
            .Setup(r => r.BeginTransactionAsync())
            .ReturnsAsync(_transaction.Object);

        _repository
            .Setup(r => r.GetByProductIdAsync(5))
            .ReturnsAsync(inventory);

        var result = await CreateService().AdjustStockAsync(
            5, -5, "Damaged items");

        Assert.Equal(15, inventory.AvailableStock);
        Assert.Equal(15, inventory.Product.StockQuantity);
        Assert.Equal(15, result.AvailableStock);

        _repository.Verify(r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task AdjustStockAsync_WithInvalidProductId_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().AdjustStockAsync(
                0, 5, "Stock received"));

        _repository.Verify(
            r => r.BeginTransactionAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_WithZeroChange_ThrowsArgumentException()
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().AdjustStockAsync(
                5, 0, "No change"));

        _repository.Verify(
            r => r.BeginTransactionAsync(),
            Times.Never);
    }

    [Theory]
    [InlineData("")]
    [InlineData(" ")]
    [InlineData(null)]
    public async Task AdjustStockAsync_WithMissingReason_ThrowsArgumentException(
        string? reason)
    {
        await Assert.ThrowsAsync<ArgumentException>(
            () => CreateService().AdjustStockAsync(5, 5, reason!));

        _repository.Verify(
            r => r.BeginTransactionAsync(),
            Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_WhenInventoryDoesNotExist_ThrowsKeyNotFoundException()
    {
        _repository
            .Setup(r => r.BeginTransactionAsync())
            .ReturnsAsync(_transaction.Object);

        _repository
            .Setup(r => r.GetByProductIdAsync(99))
            .ReturnsAsync((Inventory?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(
            () => CreateService().AdjustStockAsync(
                99, 5, "Stock received"));

        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_WhenStockWouldBecomeNegative_ThrowsInvalidOperationException()
    {
        var inventory = CreateInventory(stock: 5);

        _repository
            .Setup(r => r.BeginTransactionAsync())
            .ReturnsAsync(_transaction.Object);

        _repository
            .Setup(r => r.GetByProductIdAsync(5))
            .ReturnsAsync(inventory);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().AdjustStockAsync(
                5, -10, "Stock correction"));

        Assert.Equal(5, inventory.AvailableStock);
        Assert.Equal(5, inventory.Product.StockQuantity);
        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task AdjustStockAsync_WhenStockExceedsIntMaxValue_ThrowsInvalidOperationException()
    {
        var inventory = CreateInventory(stock: int.MaxValue);

        _repository
            .Setup(r => r.BeginTransactionAsync())
            .ReturnsAsync(_transaction.Object);

        _repository
            .Setup(r => r.GetByProductIdAsync(5))
            .ReturnsAsync(inventory);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => CreateService().AdjustStockAsync(
                5, 1, "Stock correction"));

        _repository.Verify(r => r.SaveChangesAsync(), Times.Never);
    }
}