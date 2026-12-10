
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

    [Fact]
    public async Task CheckoutAsync_ShouldCreateOrderAndCalculateTotalCorrectly()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com",
            IsActive = true
        };

        var address = new Address
        {
            AddressId = 5,
            CustomerId = 1,
            AddressLine1 = "123 Main Street",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India"
        };

        var laptop = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 1000m,
            StockQuantity = 10,
            IsActive = true
        };

        var mouse = new Product
        {
            ProductId = 2,
            ProductName = "Mouse",
            Price = 25m,
            StockQuantity = 10,
            IsActive = true
        };

        var cart = new Cart
        {
            UserId = 7,
            CartItems = new List<CartItem>
        {
            new()
            {
                ProductId = 1,
                Quantity = 2,
                Product = laptop
            },
            new()
            {
                ProductId = 2,
                Quantity = 3,
                Product = mouse
            }
        }
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetAddressByIdAsync(5, 1))
            .ReturnsAsync(address);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        Order? capturedOrder = null;

        _repositoryMock
            .Setup(r => r.AddOrderAsync(It.IsAny<Order>()))
            .Callback<Order>(order =>
            {
                capturedOrder = order;
                order.OrderId = 42;
            })
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.RemoveCartItemsAsync(cart))
            .Returns(Task.CompletedTask);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressId = 5,
            PaymentMethod = "Card"
        };

        var result = await _service.CheckoutAsync(
            7,
            "customer@test.com",
            request);

        // Verify total calculation: (1000 * 2) + (25 * 3)
        Assert.Equal(2075m, result.TotalAmount);

        // Verify order details
        Assert.Equal(42, result.OrderId);
        Assert.Equal("Confirmed", result.OrderStatus);
        Assert.Equal("Successful", result.PaymentStatus);

        // Verify item price snapshots
        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1000m, result.Items[0].UnitPrice);
        Assert.Equal(2000m, result.Items[0].SubTotal);
        Assert.Equal(25m, result.Items[1].UnitPrice);
        Assert.Equal(75m, result.Items[1].SubTotal);

        // Verify inventory updates
        Assert.Equal(8, laptop.StockQuantity);
        Assert.Equal(7, mouse.StockQuantity);

        // Verify order was saved
        Assert.NotNull(capturedOrder);
        Assert.Equal(2075m, capturedOrder.TotalAmount);
        Assert.Equal(2, capturedOrder.OrderItems.Count);
        Assert.Equal(2075m, capturedOrder.Payments.First().Amount);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()),
            Times.Once);

        _repositoryMock.Verify(
            r => r.RemoveCartItemsAsync(cart),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Once);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task CheckoutAsync_ShouldRejectEmptyCart()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var address = new Address { AddressId = 5, CustomerId = 1 };

        var cart = new Cart
        {
            UserId = 7,
            CartItems = new List<CartItem>()
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetAddressByIdAsync(5, 1))
            .ReturnsAsync(address);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressId = 5,
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Your cart is empty.", exception.Message);

        _repositoryMock.Verify(r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-2)]
    public async Task CheckoutAsync_ShouldRejectInvalidQuantity(int quantity)
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var address = new Address { AddressId = 5, CustomerId = 1 };

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 1000m,
            StockQuantity = 10,
            IsActive = true
        };

        var cart = new Cart
        {
            UserId = 7,
            CartItems = new List<CartItem>
        {
            new()
            {
                ProductId = 1,
                Quantity = quantity,
                Product = product
            }
        }
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetAddressByIdAsync(5, 1))
            .ReturnsAsync(address);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressId = 5,
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Cart contains an invalid quantity.", exception.Message);

        _repositoryMock.Verify(r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_ShouldRejectInsufficientStock()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var address = new Address { AddressId = 5, CustomerId = 1 };

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 1000m,
            StockQuantity = 2,
            IsActive = true
        };

        var cart = new Cart
        {
            UserId = 7,
            CartItems = new List<CartItem>
        {
            new()
            {
                ProductId = 1,
                Quantity = 5,
                Product = product
            }
        }
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetAddressByIdAsync(5, 1))
            .ReturnsAsync(address);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressId = 5,
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Insufficient stock for Laptop.", exception.Message);

        Assert.Equal(2, product.StockQuantity);

        _repositoryMock.Verify(r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);
        _repositoryMock.Verify(r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_ShouldNotCommitWhenSavingOrderFails()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var address = new Address
        {
            AddressId = 5,
            CustomerId = 1
        };

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 1000m,
            StockQuantity = 10,
            IsActive = true
        };

        var cart = new Cart
        {
            UserId = 7,
            CartItems = new List<CartItem>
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
            .Setup(r => r.GetAddressByIdAsync(5, 1))
            .ReturnsAsync(address);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        _repositoryMock
            .Setup(r => r.AddOrderAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.RemoveCartItemsAsync(cart))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.SaveChangesAsync())
            .ThrowsAsync(new Exception("Simulated database failure"));

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressId = 5,
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Simulated database failure", exception.Message);

        // Transaction must never be committed.
        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);

        // Uncommitted transaction must be disposed.
        _transactionMock.Verify(
            t => t.DisposeAsync(),
            Times.Once);
    }

    [Fact]
    public async Task GetOrderHistoryAsync_ShouldReturnCustomerOrders()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var orders = new List<Order>
    {
        new()
        {
            OrderId = 10,
            OrderNumber = "ORD-001",
            OrderDate = DateTime.UtcNow,
            TotalAmount = 2075m,
            OrderStatus = "Confirmed"
        },
        new()
        {
            OrderId = 11,
            OrderNumber = "ORD-002",
            OrderDate = DateTime.UtcNow,
            TotalAmount = 500m,
            OrderStatus = "Delivered"
        }
    };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetOrderHistoryAsync(1))
            .ReturnsAsync(orders);

        var result = await _service.GetOrderHistoryAsync(
            7, "customer@test.com");

        Assert.Equal(2, result.Count);
        Assert.Equal("ORD-001", result[0].OrderNumber);
        Assert.Equal(2075m, result[0].TotalAmount);
        Assert.Equal("Confirmed", result[0].OrderStatus);

        Assert.Equal("ORD-002", result[1].OrderNumber);
        Assert.Equal(500m, result[1].TotalAmount);
        Assert.Equal("Delivered", result[1].OrderStatus);

        _repositoryMock.Verify(
            r => r.GetOrderHistoryAsync(1),
            Times.Once);
    }

    [Fact]
    public async Task GetOrderDetailsAsync_ShouldReturnOrderDetailsAndItems()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var order = new Order
        {
            OrderId = 10,
            CustomerId = 1,
            OrderNumber = "ORD-001",
            OrderDate = DateTime.UtcNow,
            TotalAmount = 2075m,
            OrderStatus = "Confirmed",
            ShippingAddressLine1 = "123 Main Street",
            ShippingCity = "Chennai",
            ShippingState = "Tamil Nadu",
            ShippingPostalCode = "600001",
            ShippingCountry = "India",
            OrderItems = new List<OrderItem>
        {
            new()
            {
                ProductId = 1,
                ProductName = "Laptop",
                Quantity = 2,
                UnitPrice = 1000m,
                SubTotal = 2000m
            },
            new()
            {
                ProductId = 2,
                ProductName = "Mouse",
                Quantity = 3,
                UnitPrice = 25m,
                SubTotal = 75m
            }
        },
            Payments = new List<Payment>
        {
            new()
            {
                PaymentStatus = "Successful"
            }
        }
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetOrderDetailsAsync(10, 1))
            .ReturnsAsync(order);

        var result = await _service.GetOrderDetailsAsync(
            7, "customer@test.com", 10);

        Assert.NotNull(result);
        Assert.Equal(10, result.OrderId);
        Assert.Equal("ORD-001", result.OrderNumber);
        Assert.Equal(2075m, result.TotalAmount);
        Assert.Equal("Confirmed", result.OrderStatus);
        Assert.Equal("Successful", result.PaymentStatus);

        Assert.Equal("123 Main Street", result.ShippingAddressLine1);
        Assert.Equal("Chennai", result.ShippingCity);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal("Laptop", result.Items[0].ProductName);
        Assert.Equal(2000m, result.Items[0].SubTotal);
        Assert.Equal("Mouse", result.Items[1].ProductName);
        Assert.Equal(75m, result.Items[1].SubTotal);

        _repositoryMock.Verify(
            r => r.GetOrderDetailsAsync(10, 1),
            Times.Once);
    }

    [Fact]
    public async Task GetOrderDetailsAsync_ShouldNotReturnAnotherCustomersOrder()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        // Repository returns null when the order does not belong
        // to the requesting customer.
        _repositoryMock
            .Setup(r => r.GetOrderDetailsAsync(10, 1))
            .ReturnsAsync((Order?)null);

        var result = await _service.GetOrderDetailsAsync(
            7, "customer@test.com", 10);

        Assert.Null(result);

        // Verify the ownership-filtered repository method was used.
        _repositoryMock.Verify(
            r => r.GetOrderDetailsAsync(10, 1),
            Times.Once);
    }

}
