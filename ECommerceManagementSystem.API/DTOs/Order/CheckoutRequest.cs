using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Order;

public class CheckoutRequest
{
    [Required]
    [Range(1, int.MaxValue)]
    public int AddressId { get; set; }

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;
}