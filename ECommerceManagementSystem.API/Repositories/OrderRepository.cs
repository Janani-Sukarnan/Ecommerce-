using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace ECommerceManagementSystem.API.Repositories;

public class OrderRepository : IOrderRepository
{
    private readonly ApplicationDbContext _context;

    public OrderRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Customer?> GetCustomerByEmailAsync(string email)
    {
        var normalizedEmail = email.Trim().ToLowerInvariant();

        return await _context.Customers
            .FirstOrDefaultAsync(c =>
                c.Email.ToLower() == normalizedEmail &&
                c.IsActive);
    }

    public async Task<Address?> GetAddressByIdAsync(
        int addressId,
        int customerId)
    {
        return await _context.Addresses
            .FirstOrDefaultAsync(a =>
                a.AddressId == addressId &&
                a.CustomerId == customerId);
    }
    public async Task AddAddressAsync(Address address)
    {
        await _context.Addresses.AddAsync(address);
    }

    public async Task<Cart?> GetCartByUserIdAsync(int userId)
    {
        return await _context.Carts
            .Include(c => c.CartItems)
                .ThenInclude(ci => ci.Product)
                    .ThenInclude(p => p.Inventory)
            .FirstOrDefaultAsync(c =>
                c.UserId == userId &&
                c.IsActive);
    }

    public async Task AddOrderAsync(Order order)
    {
        await _context.Orders.AddAsync(order);
    }

    public Task RemoveCartItemsAsync(Cart cart)
    {
        _context.CartItems.RemoveRange(cart.CartItems);
        return Task.CompletedTask;
    }

    public async Task<IDbContextTransaction> BeginTransactionAsync()
    {
        return await _context.Database.BeginTransactionAsync();
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
    public async Task<List<Order>> GetOrderHistoryAsync(int customerId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }

    public async Task<Order?> GetOrderDetailsAsync(
        int orderId,
        int customerId)
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.OrderItems)
            .Include(o => o.Payments)
            .Where(o =>
                o.OrderId == orderId &&
                o.CustomerId == customerId)
            .FirstOrDefaultAsync();
    }
    public async Task<Order?> GetOrderForCancellationAsync(
    int orderId,
    int customerId)
    {
        return await _context.Orders
    .Include(o => o.OrderItems)
        .ThenInclude(i => i.Product)
            .ThenInclude(p => p.Inventory)
    .Include(o => o.Payments)
    .Include(o => o.StatusHistory)
    .FirstOrDefaultAsync(o =>
        o.OrderId == orderId &&
        o.CustomerId == customerId);
    }
    public async Task<Order?> GetOrderForStatusUpdateAsync(int orderId)
    {
        return await _context.Orders
            .Include(o => o.StatusHistory)
            .FirstOrDefaultAsync(o => o.OrderId == orderId);
    }
    public async Task<List<Order>> GetAllOrdersAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .Include(o => o.Customer)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync();
    }
}