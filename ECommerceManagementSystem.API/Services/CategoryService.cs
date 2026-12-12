
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;
using Microsoft.Extensions.Logging;

namespace ECommerceManagementSystem.API.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;
    private readonly ILogger<CategoryService> _logger;

    public CategoryService(
        ICategoryRepository categoryRepository,
        ILogger<CategoryService> logger)
    {
        _categoryRepository = categoryRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<Category>> GetAllCategoriesAsync()
    {
        return await _categoryRepository.GetAllAsync();
    }

    public async Task<Category?> GetCategoryByIdAsync(int id)
    {
        return await _categoryRepository.GetByIdAsync(id);
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        var categories = await _categoryRepository.GetAllAsync();

        bool duplicateExists = categories.Any(c =>
            string.Equals(
                c.CategoryName.Trim(),
                category.CategoryName.Trim(),
                StringComparison.OrdinalIgnoreCase));

        if (duplicateExists)
        {
            _logger.LogWarning(
                "Category creation rejected because the category name already exists.");

            throw new InvalidOperationException(
                "A category with this name already exists.");
        }

        await _categoryRepository.AddAsync(category);

        _logger.LogInformation(
            "Category created successfully. CategoryId: {CategoryId}",
            category.CategoryId);

        return category;
    }

    public async Task<Category?> UpdateCategoryAsync(int id, Category category)
    {
        var existingCategory = await _categoryRepository.GetByIdAsync(id);

        if (existingCategory == null)
        {
            _logger.LogWarning(
                "Category update failed because the category was not found. CategoryId: {CategoryId}",
                id);

            return null;
        }

        existingCategory.CategoryName = category.CategoryName;
        existingCategory.Description = category.Description;
        existingCategory.IsActive = category.IsActive;

        await _categoryRepository.UpdateAsync(existingCategory);

        _logger.LogInformation(
            "Category updated successfully. CategoryId: {CategoryId}",
            id);

        return existingCategory;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
        {
            _logger.LogWarning(
                "Category deletion failed because the category was not found. CategoryId: {CategoryId}",
                id);

            return false;
        }

        await _categoryRepository.DeleteAsync(category);

        _logger.LogInformation(
            "Category deleted successfully. CategoryId: {CategoryId}",
            id);

        return true;
    }
}
