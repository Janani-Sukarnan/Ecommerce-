using Microsoft.Extensions.Logging.Abstractions;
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
        _service = new OrderService(
            _repositoryMock.Object,
            NullLogger<OrderService>.Instance);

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
            StockQuantity = 5,
            Inventory = new Inventory
            {
                ProductId = 1,
                AvailableStock = 5
            }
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
        Assert.Equal(7, product.Inventory.AvailableStock);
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

        var laptop = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 1000m,
            StockQuantity = 10,
            IsActive = true,
            Inventory = new Inventory
            {
                ProductId = 1,
                AvailableStock = 10
            }
        };

        var mouse = new Product
        {
            ProductId = 2,
            ProductName = "Mouse",
            Price = 25m,
            StockQuantity = 10,
            IsActive = true,
            Inventory = new Inventory
            {
                ProductId = 2,
                AvailableStock = 10
            }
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

        Address? capturedAddress = null;
        Order? capturedOrder = null;

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        _repositoryMock
            .Setup(r => r.AddAddressAsync(It.IsAny<Address>()))
            .Callback<Address>(address =>
            {
                capturedAddress = address;
                address.AddressId = 5;
            })
            .Returns(Task.CompletedTask);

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
            AddressLine1 = "123 Main Street",
            AddressLine2 = "Near Bus Stand",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India",
            PaymentMethod = "Card"
        };

        var result = await _service.CheckoutAsync(
            7,
            "customer@test.com",
            request);

        Assert.Equal(2075m, result.TotalAmount);

        Assert.Equal(42, result.OrderId);
        Assert.Equal("Confirmed", result.OrderStatus);
        Assert.Equal("Successful", result.PaymentStatus);

        Assert.NotNull(capturedAddress);
        Assert.Equal(1, capturedAddress.CustomerId);
        Assert.Equal(5, capturedAddress.AddressId);
        Assert.Equal("123 Main Street", capturedAddress.AddressLine1);
        Assert.Equal("Near Bus Stand", capturedAddress.AddressLine2);
        Assert.Equal("Chennai", capturedAddress.City);
        Assert.Equal("Tamil Nadu", capturedAddress.State);
        Assert.Equal("600001", capturedAddress.PostalCode);
        Assert.Equal("India", capturedAddress.Country);

        Assert.Equal(2, result.Items.Count);
        Assert.Equal(1000m, result.Items[0].UnitPrice);
        Assert.Equal(2000m, result.Items[0].SubTotal);
        Assert.Equal(25m, result.Items[1].UnitPrice);
        Assert.Equal(75m, result.Items[1].SubTotal);

        Assert.Equal(8, laptop.StockQuantity);
        Assert.Equal(8, laptop.Inventory.AvailableStock);
        Assert.Equal(7, mouse.StockQuantity);
        Assert.Equal(7, mouse.Inventory.AvailableStock);

        Assert.NotNull(capturedOrder);
        Assert.Equal(2075m, capturedOrder.TotalAmount);
        Assert.Equal(5, capturedOrder.AddressId);
        Assert.Equal(2, capturedOrder.OrderItems.Count);
        Assert.Equal(2075m, capturedOrder.Payments.First().Amount);

        _repositoryMock.Verify(
            r => r.AddAddressAsync(It.IsAny<Address>()),
            Times.Once);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()),
            Times.Once);

        _repositoryMock.Verify(
            r => r.RemoveCartItemsAsync(cart),
            Times.Once);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Exactly(2));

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

        var cart = new Cart
        {
            UserId = 7,
            CartItems = new List<CartItem>()
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressLine1 = "123 Main Street",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India",
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Your cart is empty.", exception.Message);

        _repositoryMock.Verify(
            r => r.AddAddressAsync(It.IsAny<Address>()), Times.Never);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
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
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressLine1 = "123 Main Street",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India",
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Cart contains an invalid quantity.", exception.Message);

        _repositoryMock.Verify(
            r => r.AddAddressAsync(It.IsAny<Address>()), Times.Never);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_ShouldRejectInsufficientStock()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 1000m,
            StockQuantity = 2,
            IsActive = true,
            Inventory = new Inventory
            {
                ProductId = 1,
                AvailableStock = 2
            }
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
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressLine1 = "123 Main Street",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India",
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Insufficient stock for Laptop.", exception.Message);

        Assert.Equal(2, product.StockQuantity);
        Assert.Equal(2, product.Inventory.AvailableStock);

        _repositoryMock.Verify(
            r => r.AddAddressAsync(It.IsAny<Address>()), Times.Never);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);
    }

    [Fact]
    public async Task CheckoutAsync_ShouldNotCommitWhenSavingOrderFails()
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 1000m,
            StockQuantity = 10,
            IsActive = true,
            Inventory = new Inventory
            {
                ProductId = 1,
                AvailableStock = 10
            }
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
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        _repositoryMock
            .Setup(r => r.AddAddressAsync(It.IsAny<Address>()))
            .Callback<Address>(address => address.AddressId = 5)
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.AddOrderAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .Setup(r => r.RemoveCartItemsAsync(cart))
            .Returns(Task.CompletedTask);

        _repositoryMock
            .SetupSequence(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask)
            .ThrowsAsync(new Exception("Simulated database failure"));

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressLine1 = "123 Main Street",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India",
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<Exception>(() =>
            _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal("Simulated database failure", exception.Message);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()),
            Times.Never);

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

        _repositoryMock
            .Setup(r => r.GetOrderDetailsAsync(10, 1))
            .ReturnsAsync((Order?)null);

        var result = await _service.GetOrderDetailsAsync(
            7, "customer@test.com", 10);

        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.GetOrderDetailsAsync(10, 1),
            Times.Once);
    }

    [Theory]
    [InlineData("missing-product", "Cart contains an unavailable product.")]
    [InlineData("inactive-product", "Cart contains an unavailable product.")]
    [InlineData("missing-inventory", "Inventory record is missing for Laptop.")]
    [InlineData("negative-price", "Product has an invalid price.")]
    public async Task CheckoutAsync_ShouldRejectUnavailableOrInvalidProducts(
        string scenario,
        string expectedMessage)
    {
        var customer = new Customer
        {
            CustomerId = 1,
            Email = "customer@test.com"
        };

        Product? product = scenario == "missing-product"
            ? null
            : new Product
            {
                ProductId = 1,
                ProductName = "Laptop",
                Price = scenario == "negative-price" ? -100m : 1000m,
                StockQuantity = 10,
                IsActive = scenario != "inactive-product",
                Inventory = scenario == "missing-inventory"
                    ? null
                    : new Inventory
                    {
                        ProductId = 1,
                        AvailableStock = 10
                    }
            };

        var cart = new Cart
        {
            UserId = 7,
            CartItems = new List<CartItem>
            {
                new()
                {
                    ProductId = 1,
                    Quantity = 1,
                    Product = product!
                }
            }
        };

        _repositoryMock
            .Setup(r => r.GetCustomerByEmailAsync("customer@test.com"))
            .ReturnsAsync(customer);

        _repositoryMock
            .Setup(r => r.GetCartByUserIdAsync(7))
            .ReturnsAsync(cart);

        var request = new ECommerceManagementSystem.API.DTOs.Order.CheckoutRequest
        {
            AddressLine1 = "123 Main Street",
            City = "Chennai",
            State = "Tamil Nadu",
            PostalCode = "600001",
            Country = "India",
            PaymentMethod = "Card"
        };

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(
            () => _service.CheckoutAsync(7, "customer@test.com", request));

        Assert.Equal(expectedMessage, exception.Message);

        _repositoryMock.Verify(
            r => r.AddAddressAsync(It.IsAny<Address>()), Times.Never);

        _repositoryMock.Verify(
            r => r.AddOrderAsync(It.IsAny<Order>()), Times.Never);

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(), Times.Never);

        _transactionMock.Verify(
            t => t.CommitAsync(It.IsAny<CancellationToken>()), Times.Never);
    }

}
