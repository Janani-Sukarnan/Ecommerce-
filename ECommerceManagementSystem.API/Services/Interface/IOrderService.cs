using ECommerceManagementSystem.API.DTOs.Order;

namespace ECommerceManagementSystem.API.Services.Interface;

public interface IOrderService
{
    Task<CheckoutResponse> CheckoutAsync(
        int userId,
        string email,
        CheckoutRequest request);
}