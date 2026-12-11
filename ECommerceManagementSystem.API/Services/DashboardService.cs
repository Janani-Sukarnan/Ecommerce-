
using ECommerceManagementSystem.API.DTOs.Dashboard;
using ECommerceManagementSystem.API.DTOs.Inventory;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;

namespace ECommerceManagementSystem.API.Services;

public class DashboardService : IDashboardService
{
    private readonly IDashboardRepository _repository;

    public DashboardService(IDashboardRepository repository)
    {
        _repository = repository;
    }

    public Task<DashboardSummaryResponse> GetSummaryAsync()
    {
        return _repository.GetSummaryAsync();
    }

    public Task<List<ProductSalesResponse>> GetSalesAsync()
    {
        return _repository.GetSalesAsync();
    }

    public Task<List<OrderStatusSummaryResponse>>
        GetOrderStatusSummaryAsync()
    {
        return _repository.GetOrderStatusSummaryAsync();
    }

    public async Task<List<InventoryResponse>> GetLowStockReportAsync()
    {
        var inventory = await _repository.GetLowStockAsync();

        return inventory.Select(i => new InventoryResponse
        {
            InventoryId = i.InventoryId,
            ProductId = i.ProductId,
            ProductName = i.Product.ProductName,
            SKU = i.Product.SKU,
            AvailableStock = i.AvailableStock,
            ReorderLevel = i.ReorderLevel,
            IsLowStock = true,
            IsOutOfStock = false,
            LastUpdated = i.LastUpdated
        }).ToList();
    }
}
