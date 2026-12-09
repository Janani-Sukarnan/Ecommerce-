namespace ECommerceManagementSystem.API.DTOs.Cart;

public class CartItemResponse
{
    public int CartItemId { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string SKU { get; set; } = string.Empty;
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
    public int AvailableStock { get; set; }
}

public class CartResponse
{
    public int CartId { get; set; }
    public List<CartItemResponse> Items { get; set; } = new();
    public int TotalItems { get; set; }
    public decimal TotalAmount { get; set; }
}
