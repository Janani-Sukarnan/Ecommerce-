using ECommerceManagementSystem.API.DTOs.Dashboard;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Moq;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class DashboardServiceTests
{
    private readonly Mock<IDashboardRepository> _repository = new();

    private DashboardService CreateService()
    {
        return new DashboardService(_repository.Object);
    }

    [Fact]
    public async Task GetSummaryAsync_ReturnsRepositoryResult()
    {
        var expected = new DashboardSummaryResponse
        {
            TotalSales = 1500,
            TotalOrders = 10,
            TotalProducts = 20,
            TotalCustomers = 8,
            PendingOrders = 2,
            ConfirmedOrders = 3,
            ProcessingOrders = 1,
            ShippedOrders = 1,
            DeliveredOrders = 2,
            CancelledOrders = 1,
            LowStockProducts = 2,
            OutOfStockProducts = 1
        };

        _repository
            .Setup(r => r.GetSummaryAsync())
            .ReturnsAsync(expected);

        var result = await CreateService().GetSummaryAsync();

        Assert.Same(expected, result);
        Assert.Equal(1500, result.TotalSales);
        Assert.Equal(10, result.TotalOrders);
        _repository.Verify(r => r.GetSummaryAsync(), Times.Once);
    }

    [Fact]
    public async Task GetSalesAsync_ReturnsRepositoryResult()
    {
        var expected = new List<ProductSalesResponse>
        {
            new()
            {
                ProductId = 5,
                ProductName = "Wireless Mouse",
                TotalQuantitySold = 3,
                TotalSales = 599
            }
        };

        _repository
            .Setup(r => r.GetSalesAsync())
            .ReturnsAsync(expected);

        var result = await CreateService().GetSalesAsync();

        Assert.Same(expected, result);
        Assert.Single(result);
        Assert.Equal("Wireless Mouse", result[0].ProductName);
        Assert.Equal(3, result[0].TotalQuantitySold);
        _repository.Verify(r => r.GetSalesAsync(), Times.Once);
    }

    [Fact]
    public async Task GetOrderStatusSummaryAsync_ReturnsRepositoryResult()
    {
        var expected = new List<OrderStatusSummaryResponse>
        {
            new()
            {
                OrderStatus = "Confirmed",
                OrderCount = 4
            },
            new()
            {
                OrderStatus = "Cancelled",
                OrderCount = 1
            }
        };

        _repository
            .Setup(r => r.GetOrderStatusSummaryAsync())
            .ReturnsAsync(expected);

        var result = await CreateService().GetOrderStatusSummaryAsync();

        Assert.Same(expected, result);
        Assert.Equal(2, result.Count);
        Assert.Equal("Confirmed", result[0].OrderStatus);
        Assert.Equal(4, result[0].OrderCount);
        _repository.Verify(r => r.GetOrderStatusSummaryAsync(), Times.Once);
    }

    [Fact]
    public async Task GetLowStockReportAsync_ReturnsMappedInventory()
    {
        var inventory = new List<Inventory>
        {
            new()
            {
                InventoryId = 1,
                ProductId = 5,
                AvailableStock = 5,
                ReorderLevel = 10,
                LastUpdated = DateTime.UtcNow,
                Product = new Product
                {
                    ProductId = 5,
                    ProductName = "Wireless Mouse",
                    SKU = "WM-001",
                    StockQuantity = 5
                }
            }
        };

        _repository
            .Setup(r => r.GetLowStockAsync())
            .ReturnsAsync(inventory);

        var result = await CreateService().GetLowStockReportAsync();

        Assert.Single(result);
        Assert.Equal(1, result[0].InventoryId);
        Assert.Equal(5, result[0].ProductId);
        Assert.Equal("Wireless Mouse", result[0].ProductName);
        Assert.Equal("WM-001", result[0].SKU);
        Assert.Equal(5, result[0].AvailableStock);
        Assert.Equal(10, result[0].ReorderLevel);
        Assert.True(result[0].IsLowStock);
        Assert.False(result[0].IsOutOfStock);

        _repository.Verify(r => r.GetLowStockAsync(), Times.Once);
    }

    [Fact]
    public async Task GetLowStockReportAsync_WhenNoInventoryExists_ReturnsEmptyList()
    {
        _repository
            .Setup(r => r.GetLowStockAsync())
            .ReturnsAsync(new List<Inventory>());

        var result = await CreateService().GetLowStockReportAsync();

        Assert.Empty(result);
    }
}