
using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Product;

public class ProductSearchRequest
{
    [StringLength(100, ErrorMessage = "Search term cannot exceed 100 characters.")]
    public string? SearchTerm { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Category ID must be greater than zero.")]
    public int? CategoryId { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? MinPrice { get; set; }

    [Range(0, double.MaxValue)]
    public decimal? MaxPrice { get; set; }

    [RegularExpression("^(name|price)$",
        ErrorMessage = "SortBy must be either 'name' or 'price'.")]
    public string SortBy { get; set; } = "name";

    [RegularExpression("^(asc|desc)$",
        ErrorMessage = "SortDirection must be either 'asc' or 'desc'.")]
    public string SortDirection { get; set; } = "asc";

    [Range(1, int.MaxValue)]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100)]
    public int PageSize { get; set; } = 10;
}
