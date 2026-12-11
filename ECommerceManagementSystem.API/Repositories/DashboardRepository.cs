
using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.DTOs.Dashboard;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using Microsoft.EntityFrameworkCore;

namespace ECommerceManagementSystem.API.Repositories;

public class DashboardRepository : IDashboardRepository
{
    private readonly ApplicationDbContext _context;

    public DashboardRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<DashboardSummaryResponse> GetSummaryAsync()
    {
        var statusCounts = await _context.Orders
            .AsNoTracking()
            .GroupBy(o => o.OrderStatus)
            .Select(g => new
            {
                Status = g.Key,
                Count = g.Count()
            })
            .ToListAsync();

        int CountStatus(string status) =>
            statusCounts.FirstOrDefault(
                x => x.Status == status)?.Count ?? 0;

        var totalSales = await _context.Payments
            .Where(p => p.PaymentStatus == "Successful")
            .SumAsync(p => (decimal?)p.Amount) ?? 0m;

        var lowStockCount = await _context.Inventory
            .CountAsync(i =>
                i.AvailableStock > 0 &&
                i.AvailableStock <= i.ReorderLevel);

        var outOfStockCount = await _context.Inventory
            .CountAsync(i => i.AvailableStock == 0);

        return new DashboardSummaryResponse
        {
            TotalSales = totalSales,
            TotalOrders = await _context.Orders.CountAsync(),
            TotalProducts = await _context.Products.CountAsync(),
            TotalCustomers = await _context.Customers.CountAsync(),
            PendingOrders = CountStatus("Pending"),
            ConfirmedOrders = CountStatus("Confirmed"),
            ProcessingOrders = CountStatus("Processing"),
            ShippedOrders = CountStatus("Shipped"),
            DeliveredOrders = CountStatus("Delivered"),
            CancelledOrders = CountStatus("Cancelled"),
            LowStockProducts = lowStockCount,
            OutOfStockProducts = outOfStockCount
        };
    }

    public async Task<List<ProductSalesResponse>> GetSalesAsync()
    {
        return await _context.OrderItems
            .AsNoTracking()
            .Where(item => item.Order.Payments.Any(
                payment => payment.PaymentStatus == "Successful"))
            .GroupBy(item => new
            {
                item.ProductId,
                item.ProductName
            })
            .Select(group => new ProductSalesResponse
            {
                ProductId = group.Key.ProductId,
                ProductName = group.Key.ProductName,
                TotalQuantitySold = group.Sum(item => item.Quantity),
                TotalSales = group.Sum(item => item.SubTotal)
            })
            .OrderByDescending(item => item.TotalSales)
            .ToListAsync();
    }

    public async Task<List<OrderStatusSummaryResponse>>
        GetOrderStatusSummaryAsync()
    {
        return await _context.Orders
            .AsNoTracking()
            .GroupBy(order => order.OrderStatus)
            .Select(group => new OrderStatusSummaryResponse
            {
                OrderStatus = group.Key,
                OrderCount = group.Count()
            })
            .OrderBy(item => item.OrderStatus)
            .ToListAsync();
    }

    public async Task<List<Inventory>> GetLowStockAsync()
    {
        return await _context.Inventory
            .AsNoTracking()
            .Include(i => i.Product)
            .Where(i =>
                i.AvailableStock > 0 &&
                i.AvailableStock <= i.ReorderLevel)
            .OrderBy(i => i.AvailableStock)
            .ToListAsync();
    }
}
