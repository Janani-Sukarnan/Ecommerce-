
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services.Interface;

namespace ECommerceManagementSystem.API.Services;

public class CategoryService : ICategoryService
{
    private readonly ICategoryRepository _categoryRepository;

    public CategoryService(ICategoryRepository categoryRepository)
    {
        _categoryRepository = categoryRepository;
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
            throw new InvalidOperationException("A category with this name already exists.");

        await _categoryRepository.AddAsync(category);
        return category;
    }


    public async Task<Category?> UpdateCategoryAsync(int id, Category category)
    {
        var existingCategory = await _categoryRepository.GetByIdAsync(id);

        if (existingCategory == null)
            return null;

        existingCategory.CategoryName = category.CategoryName;
        existingCategory.Description = category.Description;
        existingCategory.IsActive = category.IsActive;

        await _categoryRepository.UpdateAsync(existingCategory);

        return existingCategory;
    }

    public async Task<bool> DeleteCategoryAsync(int id)
    {
        var category = await _categoryRepository.GetByIdAsync(id);

        if (category == null)
            return false;

        await _categoryRepository.DeleteAsync(category);
        return true;
    }
}
