using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Order;

public class UpdateOrderStatusRequest
{
    [Required]
    [RegularExpression(
        "^(Processing|Shipped|Delivered)$",
        ErrorMessage = "Status must be Processing, Shipped, or Delivered.")]
    public string OrderStatus { get; set; } = string.Empty;
}