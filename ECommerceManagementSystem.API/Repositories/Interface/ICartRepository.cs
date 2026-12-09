using ECommerceManagementSystem.API.Entities;

namespace ECommerceManagementSystem.API.Repositories.Interface;

public interface ICartRepository
{
    Task<Cart?> GetCartByUserIdAsync(int userId);
    Task<Cart> CreateCartAsync(int userId);
    Task<Product?> GetProductByIdAsync(int productId);
    Task<CartItem?> GetCartItemAsync(int cartId, int productId);
    Task<CartItem?> GetCartItemByIdAsync(int cartItemId);
    Task AddCartItemAsync(CartItem cartItem);
    Task RemoveCartItemAsync(CartItem cartItem);
    Task SaveChangesAsync();
}
