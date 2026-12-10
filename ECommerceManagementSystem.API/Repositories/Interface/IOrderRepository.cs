using ECommerceManagementSystem.API.Entities;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerceManagementSystem.API.Repositories.Interface;

public interface IOrderRepository
{
    Task<Customer?> GetCustomerByEmailAsync(string email);

    Task<Address?> GetAddressByIdAsync(
        int addressId,
        int customerId);

    Task<Cart?> GetCartByUserIdAsync(int userId);

    Task AddOrderAsync(Order order);

    Task RemoveCartItemsAsync(Cart cart);

    Task<IDbContextTransaction> BeginTransactionAsync();

    Task SaveChangesAsync();
}