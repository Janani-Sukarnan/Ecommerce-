using ECommerceManagementSystem.API.DTOs.Cart;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Moq;
using Microsoft.Extensions.Logging.Abstractions;
namespace ECommerceManagementSystem.Tests;

public class CartServiceTests
{
    private readonly Mock<ICartRepository> _repositoryMock = new();
    private readonly CartService _cartService;

    public CartServiceTests()
    {
        _cartService = new CartService(
            _repositoryMock.Object,
            NullLogger<CartService>.Instance);
    }
    private static Product CreateProduct(int id = 1, int stock = 10)
    {
        return new Product
        {
            ProductId = id,
            ProductName = "Laptop",
            SKU = "LAP-001",
            Price = 50000,
            StockQuantity = stock,
            IsActive = true
        };
    }

    private static Cart CreateCart(int userId = 1)
    {
        return new Cart
        {
            CartId = 1,
            UserId = userId,
            IsActive = true,
            CartItems = new List<CartItem>()
        };
    }

    [Fact]
    public async Task AddItemAsync_ShouldAddNewItemToCart()
    {
        var cart = CreateCart();
        var product = CreateProduct();

        _repositoryMock.Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);
        _repositoryMock.Setup(r => r.GetCartByUserIdAsync(1))
            .ReturnsAsync(cart);
        _repositoryMock.Setup(r => r.GetCartItemAsync(1, 1))
            .ReturnsAsync((CartItem?)null);

        _repositoryMock.Setup(r => r.AddCartItemAsync(It.IsAny<CartItem>()))
            .Callback<CartItem>(item =>
            {
                item.Product = product;
                cart.CartItems.Add(item);
            })
            .Returns(Task.CompletedTask);

        _repositoryMock.Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _cartService.AddItemAsync(1,
            new AddCartItemRequest { ProductId = 1, Quantity = 2 });

        Assert.Single(result.Items);
        Assert.Equal(2, result.TotalItems);
        Assert.Equal(100000, result.TotalAmount);
    }

    [Fact]
    public async Task AddItemAsync_ShouldIncreaseExistingItemQuantity()
    {
        var product = CreateProduct();
        var cart = CreateCart();
        var item = new CartItem
        {
            CartItemId = 1,
            CartId = 1,
            ProductId = 1,
            Quantity = 2,
            Product = product,
            Cart = cart
        };
        cart.CartItems.Add(item);

        _repositoryMock.Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);
        _repositoryMock.Setup(r => r.GetCartByUserIdAsync(1))
            .ReturnsAsync(cart);
        _repositoryMock.Setup(r => r.GetCartItemAsync(1, 1))
            .ReturnsAsync(item);
        _repositoryMock.Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _cartService.AddItemAsync(1,
            new AddCartItemRequest { ProductId = 1, Quantity = 3 });

        Assert.Equal(5, item.Quantity);
        Assert.Equal(5, result.TotalItems);
    }

    [Fact]
    public async Task AddItemAsync_ShouldRejectInvalidQuantity()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _cartService.AddItemAsync(1,
                new AddCartItemRequest { ProductId = 1, Quantity = 0 }));

        _repositoryMock.Verify(
            r => r.GetProductByIdAsync(It.IsAny<int>()),
            Times.Never);
    }

    [Fact]
    public async Task AddItemAsync_ShouldRejectUnavailableProduct()
    {
        _repositoryMock.Setup(r => r.GetProductByIdAsync(99))
            .ReturnsAsync((Product?)null);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _cartService.AddItemAsync(1,
                new AddCartItemRequest { ProductId = 99, Quantity = 1 }));
    }

    [Fact]
    public async Task AddItemAsync_ShouldRejectInsufficientStock()
    {
        var cart = CreateCart();
        var product = CreateProduct(stock: 2);

        _repositoryMock.Setup(r => r.GetProductByIdAsync(1))
            .ReturnsAsync(product);
        _repositoryMock.Setup(r => r.GetCartByUserIdAsync(1))
            .ReturnsAsync(cart);
        _repositoryMock.Setup(r => r.GetCartItemAsync(1, 1))
            .ReturnsAsync((CartItem?)null);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            _cartService.AddItemAsync(1,
                new AddCartItemRequest { ProductId = 1, Quantity = 3 }));

        _repositoryMock.Verify(
            r => r.AddCartItemAsync(It.IsAny<CartItem>()),
            Times.Never);
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldUpdateQuantity()
    {
        var product = CreateProduct();
        var cart = CreateCart();
        var item = new CartItem
        {
            CartItemId = 1,
            CartId = 1,
            ProductId = 1,
            Quantity = 2,
            Product = product,
            Cart = cart
        };
        cart.CartItems.Add(item);

        _repositoryMock.Setup(r => r.GetCartItemByIdAsync(1))
            .ReturnsAsync(item);
        _repositoryMock.Setup(r => r.GetCartByUserIdAsync(1))
            .ReturnsAsync(cart);
        _repositoryMock.Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _cartService.UpdateItemAsync(1, 1,
            new UpdateCartItemRequest { Quantity = 4 });

        Assert.Equal(4, item.Quantity);
        Assert.Equal(4, result.TotalItems);
    }

    [Fact]
    public async Task UpdateItemAsync_ShouldRejectAnotherUsersCartItem()
    {
        var item = new CartItem
        {
            CartItemId = 1,
            Product = CreateProduct(),
            Cart = CreateCart(userId: 2)
        };

        _repositoryMock.Setup(r => r.GetCartItemByIdAsync(1))
            .ReturnsAsync(item);

        await Assert.ThrowsAsync<KeyNotFoundException>(() =>
            _cartService.UpdateItemAsync(1, 1,
                new UpdateCartItemRequest { Quantity = 2 }));

        _repositoryMock.Verify(
            r => r.SaveChangesAsync(),
            Times.Never);
    }

    [Fact]
    public async Task RemoveItemAsync_ShouldRemoveCartItem()
    {
        var product = CreateProduct();
        var cart = CreateCart();
        var item = new CartItem
        {
            CartItemId = 1,
            CartId = 1,
            ProductId = 1,
            Quantity = 2,
            Product = product,
            Cart = cart
        };
        cart.CartItems.Add(item);

        _repositoryMock.Setup(r => r.GetCartItemByIdAsync(1))
            .ReturnsAsync(item);
        _repositoryMock.Setup(r => r.GetCartByUserIdAsync(1))
            .ReturnsAsync(cart);
        _repositoryMock.Setup(r => r.RemoveCartItemAsync(item))
            .Callback<CartItem>(cartItem => cart.CartItems.Remove(cartItem))
            .Returns(Task.CompletedTask);
        _repositoryMock.Setup(r => r.SaveChangesAsync())
            .Returns(Task.CompletedTask);

        var result = await _cartService.RemoveItemAsync(1, 1);

        Assert.Empty(result.Items);
        Assert.Equal(0, result.TotalItems);
        _repositoryMock.Verify(
            r => r.RemoveCartItemAsync(item),
            Times.Once);
    }
}
