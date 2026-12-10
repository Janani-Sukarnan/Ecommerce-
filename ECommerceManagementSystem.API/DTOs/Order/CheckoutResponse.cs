namespace ECommerceManagementSystem.API.DTOs.Order;

public class CheckoutResponse
{
    public int OrderId { get; set; }

    public string OrderNumber { get; set; } = string.Empty;

    public DateTime OrderDate { get; set; }

    public decimal TotalAmount { get; set; }

    public string OrderStatus { get; set; } = string.Empty;

    public string PaymentStatus { get; set; } = string.Empty;

    public List<OrderItemResponse> Items { get; set; } = new();
}