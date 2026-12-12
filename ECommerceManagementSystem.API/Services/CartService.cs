
using ECommerceManagementSystem.API.DTOs.Cart;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;
using Microsoft.Extensions.Logging;

namespace ECommerceManagementSystem.API.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _repository;
    private readonly ILogger<CartService> _logger;

    public CartService(
        ICartRepository repository,
        ILogger<CartService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId)
    {
        var cart = await _repository.GetCartByUserIdAsync(userId);
        return cart ?? await _repository.CreateCartAsync(userId);
    }

    public async Task<CartResponse> GetCartAsync(int userId)
    {
        var cart = await GetOrCreateCartAsync(userId);
        return MapCart(cart);
    }

    public async Task<CartResponse> AddItemAsync(
        int userId, AddCartItemRequest request)
    {
        if (request.Quantity <= 0)
        {
            _logger.LogWarning(
                "Cart item addition rejected due to invalid quantity. UserId: {UserId}",
                userId);

            throw new InvalidOperationException(
                "Quantity must be greater than zero.");
        }

        var product = await _repository.GetProductByIdAsync(request.ProductId);

        if (product == null || !product.IsActive)
        {
            _logger.LogWarning(
                "Cart item addition rejected because product is unavailable. ProductId: {ProductId}",
                request.ProductId);

            throw new KeyNotFoundException(
                "Product not found or unavailable.");
        }

        var cart = await GetOrCreateCartAsync(userId);
        var existingItem = await _repository.GetCartItemAsync(
            cart.CartId, request.ProductId);

        var newQuantity = (existingItem?.Quantity ?? 0) + request.Quantity;

        if (newQuantity > product.StockQuantity)
        {
            _logger.LogWarning(
                "Cart item addition rejected due to insufficient stock. ProductId: {ProductId}, RequestedQuantity: {RequestedQuantity}, AvailableStock: {AvailableStock}",
                request.ProductId,
                newQuantity,
                product.StockQuantity);

            throw new InvalidOperationException(
                "Insufficient product stock.");
        }

        if (existingItem != null)
        {
            existingItem.Quantity = newQuantity;
        }
        else
        {
            await _repository.AddCartItemAsync(new CartItem
            {
                CartId = cart.CartId,
                ProductId = product.ProductId,
                Quantity = request.Quantity,
                AddedAt = DateTime.UtcNow
            });
        }

        cart.UpdatedAt = DateTime.UtcNow;
        await _repository.SaveChangesAsync();

        _logger.LogInformation(
            "Cart item added successfully. UserId: {UserId}, ProductId: {ProductId}, Quantity: {Quantity}",
            userId,
            request.ProductId,
            request.Quantity);

        return MapCart(await GetOrCreateCartAsync(userId));
    }

    public async Task<CartResponse> UpdateItemAsync(
        int userId, int cartItemId, UpdateCartItemRequest request)
    {
        if (request.Quantity <= 0)
        {
            _logger.LogWarning(
                "Cart item update rejected due to invalid quantity. CartItemId: {CartItemId}, UserId: {UserId}",
                cartItemId,
                userId);

            throw new InvalidOperationException(
                "Quantity must be greater than zero.");
        }

        var item = await _repository.GetCartItemByIdAsync(cartItemId);

        if (item == null || item.Cart.UserId != userId)
        {
            _logger.LogWarning(
                "Cart item update rejected because item was not found or ownership validation failed. CartItemId: {CartItemId}, UserId: {UserId}",
                cartItemId,
                userId);

            throw new KeyNotFoundException("Cart item not found.");
        }

        if (!item.Product.IsActive)
        {
            _logger.LogWarning(
                "Cart item update rejected because product is unavailable. ProductId: {ProductId}",
                item.ProductId);

            throw new InvalidOperationException("Product is unavailable.");
        }

        if (request.Quantity > item.Product.StockQuantity)
        {
            _logger.LogWarning(
                "Cart item update rejected due to insufficient stock. ProductId: {ProductId}, RequestedQuantity: {RequestedQuantity}, AvailableStock: {AvailableStock}",
                item.ProductId,
                request.Quantity,
                item.Product.StockQuantity);

            throw new InvalidOperationException(
                "Insufficient product stock.");
        }

        item.Quantity = request.Quantity;
        item.Cart.UpdatedAt = DateTime.UtcNow;

        await _repository.SaveChangesAsync();

        _logger.LogInformation(
            "Cart item quantity updated successfully. CartItemId: {CartItemId}, UserId: {UserId}, Quantity: {Quantity}",
            cartItemId,
            userId,
            request.Quantity);

        return MapCart(await GetOrCreateCartAsync(userId));
    }

    public async Task<CartResponse> RemoveItemAsync(
        int userId, int cartItemId)
    {
        var item = await _repository.GetCartItemByIdAsync(cartItemId);

        if (item == null || item.Cart.UserId != userId)
        {
            _logger.LogWarning(
                "Cart item removal rejected because item was not found or ownership validation failed. CartItemId: {CartItemId}, UserId: {UserId}",
                cartItemId,
                userId);

            throw new KeyNotFoundException("Cart item not found.");
        }

        item.Cart.UpdatedAt = DateTime.UtcNow;

        await _repository.RemoveCartItemAsync(item);
        await _repository.SaveChangesAsync();

        _logger.LogInformation(
            "Cart item removed successfully. CartItemId: {CartItemId}, UserId: {UserId}",
            cartItemId,
            userId);

        return MapCart(await GetOrCreateCartAsync(userId));
    }

    private static CartResponse MapCart(Cart cart)
    {
        var items = cart.CartItems.Select(item => new CartItemResponse
        {
            CartItemId = item.CartItemId,
            ProductId = item.ProductId,
            ProductName = item.Product.ProductName,
            SKU = item.Product.SKU,
            UnitPrice = item.Product.Price,
            Quantity = item.Quantity,
            Subtotal = item.Product.Price * item.Quantity,
            AvailableStock = item.Product.StockQuantity
        }).ToList();

        return new CartResponse
        {
            CartId = cart.CartId,
            Items = items,
            TotalItems = items.Sum(item => item.Quantity),
            TotalAmount = items.Sum(item => item.Subtotal)
        };
    }
}
