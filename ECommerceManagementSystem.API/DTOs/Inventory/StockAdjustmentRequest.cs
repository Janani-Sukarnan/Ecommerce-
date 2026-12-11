
using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Inventory;

public class StockAdjustmentRequest
{
    [Required]
    [Range(-1000000, 1000000)]
    public int QuantityChange { get; set; }

    [Required]
    [StringLength(250, MinimumLength = 3)]
    public string Reason { get; set; } = string.Empty;
}
