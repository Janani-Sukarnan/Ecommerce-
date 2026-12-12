using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ECommerceManagementSystem.API.DTOs.Category;

public class UpdateCategoryRequest
{
    [Required]
    [StringLength(100)]
    public string CategoryName { get; set; } = string.Empty;

    [StringLength(500)]
    public string? Description { get; set; }

    [JsonRequired]
    public bool IsActive { get; set; }
}