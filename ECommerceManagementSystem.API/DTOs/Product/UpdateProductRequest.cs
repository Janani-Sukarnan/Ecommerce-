
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECommerceManagementSystem.API.DTOs.Product;

public class UpdateProductRequest
{
    [Required]
    [StringLength(200)]
    public string ProductName { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required]
    [StringLength(50)]
    public string SKU { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.01", "9999999999999999")]
    public decimal Price { get; set; }

    [JsonRequired]
    [Range(0, int.MaxValue)]
    public int StockQuantity { get; set; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }

    [JsonRequired]
    public bool IsActive { get; set; }
}
