
namespace ECommerceManagementSystem.API.Entities;

public class Inventory
{
    public int InventoryId { get; set; }

    public int ProductId { get; set; }

    public int AvailableStock { get; set; }

    public int ReorderLevel { get; set; } = 10;

    public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
}
