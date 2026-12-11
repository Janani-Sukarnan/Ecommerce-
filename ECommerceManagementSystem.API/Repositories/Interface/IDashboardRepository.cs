
using ECommerceManagementSystem.API.DTOs.Dashboard;
using ECommerceManagementSystem.API.Entities;

namespace ECommerceManagementSystem.API.Repositories.Interface;

public interface IDashboardRepository
{
    Task<DashboardSummaryResponse> GetSummaryAsync();
    Task<List<ProductSalesResponse>> GetSalesAsync();
    Task<List<OrderStatusSummaryResponse>> GetOrderStatusSummaryAsync();
    Task<List<Inventory>> GetLowStockAsync();
}
