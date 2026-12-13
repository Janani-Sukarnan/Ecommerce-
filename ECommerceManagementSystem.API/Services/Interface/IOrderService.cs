using ECommerceManagementSystem.API.DTOs.Order;

namespace ECommerceManagementSystem.API.Services.Interface;

public interface IOrderService
{
    Task<CheckoutResponse> CheckoutAsync(
        int userId,
        string email,
        CheckoutRequest request);
    Task<List<OrderHistoryResponse>> GetOrderHistoryAsync(
    int userId,
    string email);
    Task<List<AdminOrderResponse>> GetAllOrdersAsync();
    Task<OrderDetailsResponse?> GetOrderDetailsAsync(
        int userId,
        string email,
        int orderId);
    Task CancelOrderAsync(int userId, string email, int orderId);
    Task UpdateOrderStatusAsync(int orderId, string newStatus);
}