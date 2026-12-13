using ECommerceManagementSystem.API.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerceManagementSystem.API.Repositories.Interface;

public interface IOrderRepository
{
    Task<Customer?> GetCustomerByEmailAsync(string email);

    Task<Address?> GetAddressByIdAsync(
        int addressId,
        int customerId);
    Task AddAddressAsync(Address address);
    Task<Cart?> GetCartByUserIdAsync(int userId);
    Task<List<Order>> GetAllOrdersAsync();
    Task AddOrderAsync(Order order);

    Task RemoveCartItemsAsync(Cart cart);

    Task<IDbContextTransaction> BeginTransactionAsync();

    Task SaveChangesAsync();
    Task<List<Order>> GetOrderHistoryAsync(int customerId);

    Task<Order?> GetOrderDetailsAsync(int orderId, int customerId);
    Task<Order?> GetOrderForCancellationAsync(int orderId, int customerId);
    Task<Order?> GetOrderForStatusUpdateAsync(int orderId);

}