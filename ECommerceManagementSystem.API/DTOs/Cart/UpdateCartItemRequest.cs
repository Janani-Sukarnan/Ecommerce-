using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Cart;

public class UpdateCartItemRequest
{
    [Range(1, int.MaxValue)]
    public int Quantity { get; set; }
}
