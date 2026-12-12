
using Microsoft.AspNetCore.Authorization;
using ECommerceManagementSystem.API.DTOs.Category;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Services.Interface;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoryController : ControllerBase
{
    private readonly ICategoryService _categoryService;

    public CategoryController(ICategoryService categoryService)
    {
        _categoryService = categoryService;
    }

    // GET: api/category
    [HttpGet]
    public async Task<ActionResult<IEnumerable<CategoryResponse>>> GetAllCategories()
    {
        var categories = await _categoryService.GetAllCategoriesAsync();

        var response = categories.Select(category => new CategoryResponse
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        });

        return Ok(response);
    }

    // GET: api/category/{id}
    [HttpGet("{id:int}")]
    public async Task<ActionResult<CategoryResponse>> GetCategoryById(int id)
    {
        var category = await _categoryService.GetCategoryByIdAsync(id);

        if (category == null)
            return NotFound();

        var response = new CategoryResponse
        {
            CategoryId = category.CategoryId,
            CategoryName = category.CategoryName,
            Description = category.Description,
            IsActive = category.IsActive,
            CreatedAt = category.CreatedAt
        };

        return Ok(response);
    }

    // POST: api/category
    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<CategoryResponse>> CreateCategory(
        CreateCategoryRequest request)
    {
        try
        {
            var category = new Category
            {
                CategoryName = request.CategoryName,
                Description = request.Description
            };

            var createdCategory =
                await _categoryService.CreateCategoryAsync(category);

            var response = new CategoryResponse
            {
                CategoryId = createdCategory.CategoryId,
                CategoryName = createdCategory.CategoryName,
                Description = createdCategory.Description,
                IsActive = createdCategory.IsActive,
                CreatedAt = createdCategory.CreatedAt
            };

            return CreatedAtAction(
                nameof(GetCategoryById),
                new { id = createdCategory.CategoryId },
                response);
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    // PUT: api/category/{id}
    [Authorize(Roles = "Admin")]
    [HttpPut("{id:int}")]
    public async Task<ActionResult<CategoryResponse>> UpdateCategory(
        int id, UpdateCategoryRequest request)
    {
        var category = new Category
        {
            CategoryName = request.CategoryName,
            Description = request.Description,
            IsActive = request.IsActive
        };

        var updatedCategory =
            await _categoryService.UpdateCategoryAsync(id, category);

        if (updatedCategory == null)
            return NotFound();

        var response = new CategoryResponse
        {
            CategoryId = updatedCategory.CategoryId,
            CategoryName = updatedCategory.CategoryName,
            Description = updatedCategory.Description,
            IsActive = updatedCategory.IsActive,
            CreatedAt = updatedCategory.CreatedAt
        };

        return Ok(response);
    }

    // DELETE: api/category/{id}
    [Authorize(Roles = "Admin")]
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteCategory(int id)
    {
        var deleted = await _categoryService.DeleteCategoryAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
