
using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Product;

public class ProductSearchRequest
{
    public string? SearchTerm { get; set; }

    public int? CategoryId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? MinPrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? MaxPrice { get; set; }

    public string SortBy { get; set; } = "name";

    public string SortDirection { get; set; } = "asc";

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
