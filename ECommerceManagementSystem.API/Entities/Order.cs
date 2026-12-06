
namespace ECommerceManagementSystem.API.Entities;

public class Order
{
	public int OrderId { get; set; }

	public int CustomerId { get; set; }

	public int AddressId { get; set; }

	public string OrderNumber { get; set; } = string.Empty;

	public DateTime OrderDate { get; set; }

	public decimal TotalAmount { get; set; }

	public string OrderStatus { get; set; } = "Pending";

	public DateTime CreatedAt { get; set; }

	// Shipping address snapshot
	public string ShippingAddressLine1 { get; set; } = string.Empty;

	public string? ShippingAddressLine2 { get; set; }

	public string ShippingCity { get; set; } = string.Empty;

	public string ShippingState { get; set; } = string.Empty;

	public string ShippingPostalCode { get; set; } = string.Empty;

	public string ShippingCountry { get; set; } = string.Empty;

	// Navigation properties
	public Customer Customer { get; set; } = null!;

	public Address Address { get; set; } = null!;

	public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();

	public ICollection<Payment> Payments { get; set; } = new List<Payment>();

	public ICollection<OrderStatusHistory> StatusHistory { get; set; }
		= new List<OrderStatusHistory>();
}
