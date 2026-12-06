
using System.ComponentModel.DataAnnotations;

namespace ECommerceManagementSystem.API.DTOs.Category;

public class UpdateCategoryRequest
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    public bool IsActive { get; set; }
}
