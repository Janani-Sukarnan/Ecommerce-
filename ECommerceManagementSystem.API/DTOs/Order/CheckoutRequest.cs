using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Order;

public class CheckoutRequest
{
    [Required]
    [StringLength(200)]
    public string AddressLine1 { get; set; } = string.Empty;

    [StringLength(200)]
    public string? AddressLine2 { get; set; }

    [Required]
    [StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string State { get; set; } = string.Empty;

    [Required]
    [RegularExpression(@"^[0-9]{6}$",
        ErrorMessage = "Postal code must contain exactly 6 digits.")]
    public string PostalCode { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string Country { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string PaymentMethod { get; set; } = string.Empty;
}