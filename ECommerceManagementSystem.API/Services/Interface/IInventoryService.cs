
using ECommerceManagementSystem.API.DTOs.Inventory;

namespace ECommerceManagementSystem.API.Services.Interface;

public interface IInventoryService
{
	Task<List<InventoryResponse>> GetAllAsync();
	Task<InventoryResponse> AdjustStockAsync(
		int productId,
		int quantityChange,
		string reason);

	Task<List<InventoryResponse>> GetLowStockAsync();
	Task<List<InventoryResponse>> GetOutOfStockAsync();
}
