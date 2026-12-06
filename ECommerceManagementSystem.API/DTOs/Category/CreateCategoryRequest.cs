
using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Category;

public class CreateCategoryRequest
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }
}
