
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Microsoft.EntityFrameworkCore.Storage;
using Moq;

namespace ECommerceManagementSystem.Tests;

public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _repositoryMock = new();
    private readonly Mock<IDbContextTransaction> _transactionMock = new();
    private readonly OrderService _service;

    public OrderServiceTests()
    {
        _service = new OrderService(_repositoryMock.Object);

        _repositoryMock
            .Setup(r => r.BeginTransactionAsync())
            .ReturnsAsync(_transactionMock.Object);

        _transactionMock
            .Setup(t => t.CommitAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _transactionMock
            .Setup(t => t.DisposeAsync())
            .Returns(ValueTask.CompletedTask);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);
    }

    [Fact]
    public async Task CancelOrderAsync_ShouldCancelOrderAndRestoreStock()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com",
            IsActive = true
        };

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            StockQuantity = 5
        };

        var order = new Order
        {
            OrderId = 10,
            CustomerId = 1,
            OrderStatus = "Confirmed",
            OrderItems = new List<OrderItem>
            {
                new()
                {
                    ProductId = 1,
                    Quantity = 2,
                    Product = product
                }
            }
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetOrderForCancellationAsync(10, 1))
            .ReturnsAsync(order);

        await _service.CancelOrderAsync(1, "customer@test.com", 10);

        Assert.Equal("Cancelled", order.OrderStatus);
        Assert.Equal(7, product.StockQuantity);
        Assert.Contains(order.StatusHistory,
            h => h.NewStatus == "Cancelled");

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CancelOrderAsync_ShouldRejectOrderNotOwnedByCustomer()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com",
            IsActive = true
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetOrderForCancellationAsync(10, 1))
            .ReturnsAsync((Order?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _service.CancelOrderAsync(1, "customer@test.com", 10));

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CancelOrderAsync_ShouldRejectDeliveredOrder()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com",
            IsActive = true
        };

        var order = new Order
        {
            OrderId = 10,
            CustomerId = 1,
            OrderStatus = "Delivered"
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetOrderForCancellationAsync(10, 1))
            .ReturnsAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.CancelOrderAsync(1, "customer@test.com", 10));

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldRecordStatusChange()
    {
        var order = new Order
        {
            OrderId = 10,
            OrderStatus = "Confirmed"
        };

        _repositoryMock
            .Setup(r => r.GetOrderForStatusUpdateAsync(10))
            .ReturnsAsync(order);

        await _service.UpdateOrderStatusAsync(10, "Processing");

        Assert.Equal("Processing", order.OrderStatus);
        Assert.Contains(order.StatusHistory,
            h => h.PreviousStatus == "Confirmed"
                 && h.NewStatus == "Processing");

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Once);
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_ShouldRejectInvalidTransition()
    {
        var order = new Order
        {
            OrderId = 10,
            OrderStatus = "Confirmed"
        };

        _repositoryMock
            .Setup(r => r.GetOrderForStatusUpdateAsync(10))
            .ReturnsAsync(order);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _service.UpdateOrderStatusAsync(10, "Delivered"));

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }
}
