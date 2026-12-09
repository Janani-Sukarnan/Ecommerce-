using ECommerceManagementSystem.API.DTOs.Cart;

namespace ECommerceManagementSystem.API.Services.Interface;

public interface ICartService
{
    Task<CartResponse> GetCartAsync(int userId);
    Task<CartResponse> AddItemAsync(int userId, AddCartItemRequest request);
    Task<CartResponse> UpdateItemAsync(
        int userId, int cartItemId, UpdateCartItemRequest request);
    Task<CartResponse> RemoveItemAsync(int userId, int cartItemId);
}
