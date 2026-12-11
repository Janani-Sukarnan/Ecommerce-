
using ECommerceManagementSystem.API.DTOs.Inventory;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;
using ECommerceManagementSystem.API.Entities;
namespace ECommerceManagementSystem.API.Services;

public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(
        IInventoryRepository repository,
        ILogger<InventoryService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<InventoryResponse>> GetAllAsync()
    {
        var inventory = await _repository.GetAllAsync();
        return inventory.Select(Map).ToList();
    }

    public async Task<InventoryResponse> AdjustStockAsync(
        int productId,
        int quantityChange,
        string reason)
    {
        if (productId <= 0)
            throw new ArgumentException("Invalid product ID.");

        if (quantityChange == 0)
            throw new ArgumentException("Stock adjustment cannot be zero.");

        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Adjustment reason is required.");

        await using var transaction =
            await _repository.BeginTransactionAsync();

        var inventory = await _repository.GetByProductIdAsync(productId);

        if (inventory is null)
            throw new KeyNotFoundException("Inventory record not found.");

        var newStock = (long)inventory.AvailableStock + quantityChange;

        if (newStock < 0)
            throw new InvalidOperationException(
                "Stock adjustment would result in negative inventory.");

        if (newStock > int.MaxValue)
            throw new InvalidOperationException(
                "Stock quantity exceeds the supported limit.");

        // Keep both stock columns synchronized.
        inventory.AvailableStock = (int)newStock;
        inventory.Product.StockQuantity = (int)newStock;
        inventory.LastUpdated = DateTime.UtcNow;

        await _repository.SaveChangesAsync();
        await transaction.CommitAsync();

        _logger.LogInformation(
            "Stock adjusted for product {ProductId}. Change: {QuantityChange}. Reason: {Reason}",
            productId,
            quantityChange,
            reason.Trim());

        return Map(inventory);
    }

    public async Task<List<InventoryResponse>> GetLowStockAsync()
    {
        var inventory = await _repository.GetAllAsync();

        return inventory
            .Where(i => i.AvailableStock > 0 &&
                        i.AvailableStock <= i.ReorderLevel)
            .Select(Map)
            .ToList();
    }

    public async Task<List<InventoryResponse>> GetOutOfStockAsync()
    {
        var inventory = await _repository.GetAllAsync();

        return inventory
            .Where(i => i.AvailableStock == 0)
            .Select(Map)
            .ToList();
    }

    private static InventoryResponse Map(
        Entities.Inventory inventory)
    {
        return new InventoryResponse
        {
            InventoryId = inventory.InventoryId,
            ProductId = inventory.ProductId,
            ProductName = inventory.Product.ProductName,
            SKU = inventory.Product.SKU,
            AvailableStock = inventory.AvailableStock,
            ReorderLevel = inventory.ReorderLevel,
            IsLowStock = inventory.AvailableStock > 0 &&
                         inventory.AvailableStock <= inventory.ReorderLevel,
            IsOutOfStock = inventory.AvailableStock == 0,
            LastUpdated = inventory.LastUpdated
        };
    }
}
