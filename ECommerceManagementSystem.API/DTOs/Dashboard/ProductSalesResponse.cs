
namespace ECommerceManagementSystem.API.DTOs.Dashboard;

public class ProductSalesResponse
{
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int TotalQuantitySold { get; set; }
    public decimal TotalSales { get; set; }
}
