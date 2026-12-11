
using ECommerceManagementSystem.API.DTOs.Dashboard;
using ECommerceManagementSystem.API.DTOs.Inventory;

namespace ECommerceManagementSystem.API.Services.Interface;

public interface IDashboardService
{
    Task<DashboardSummaryResponse> GetSummaryAsync();
    Task<List<ProductSalesResponse>> GetSalesAsync();
    Task<List<OrderStatusSummaryResponse>> GetOrderStatusSummaryAsync();
    Task<List<InventoryResponse>> GetLowStockReportAsync();
}
