using Microsoft.Extensions.Logging.Abstractions;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Moq;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class CategoryServiceTests
{
    private readonly Mock<ICategoryRepository> _repositoryMock;
    private readonly CategoryService _categoryService;

    public CategoryServiceTests()
    {
        _repositoryMock = new Mock<ICategoryRepository>();

        _categoryService = new CategoryService(
            _repositoryMock.Object,
            NullLogger<CategoryService>.Instance);
    }

    [Fact]
    public async Task GetCategoryByIdAsync_ShouldReturnCategory()
    {
        // Arrange
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Electronic products",
            IsActive = true
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        // Act
        var result = await _categoryService.GetCategoryByIdAsync(1);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Electronics", result.CategoryName);
    }

    [Fact]
    public async Task CreateCategoryAsync_ShouldAddCategory()
    {
        // Arrange
        var category = new Category
        {
            CategoryName = "Books",
            Description = "Books and magazines"
        };

        _repositoryMock
            .Setup(r => r.AddAsync(category))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _categoryService.CreateCategoryAsync(category);

        // Assert
        Assert.Equal(category, result);

        _repositoryMock.Verify(
            r => r.AddAsync(category),
            Times.Once);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldUpdateExistingCategory()
    {
        // Arrange
        var existingCategory = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Old description",
            IsActive = true
        };

        var updatedCategory = new Category
        {
            CategoryName = "Home Appliances",
            Description = "Updated description",
            IsActive = false
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(existingCategory);

        _repositoryMock
            .Setup(r => r.UpdateAsync(existingCategory))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _categoryService.UpdateCategoryAsync(
            1, updatedCategory);

        // Assert
        Assert.NotNull(result);
        Assert.Equal("Home Appliances", result.CategoryName);
        Assert.Equal("Updated description", result.Description);
        Assert.False(result.IsActive);

        _repositoryMock.Verify(
            r => r.UpdateAsync(existingCategory),
            Times.Once);
    }

    [Fact]
    public async Task UpdateCategoryAsync_ShouldReturnNull_WhenCategoryDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        // Act
        var result = await _categoryService.UpdateCategoryAsync(
            99, new Category());

        // Assert
        Assert.Null(result);

        _repositoryMock.Verify(
            r => r.UpdateAsync(It.IsAny<Category>()),
            Times.Never);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ShouldDeleteExistingCategory()
    {
        // Arrange
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics"
        };

        _repositoryMock
            .Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(category);

        _repositoryMock
            .Setup(r => r.DeleteAsync(category))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _categoryService.DeleteCategoryAsync(1);

        // Assert
        Assert.True(result);

        _repositoryMock.Verify(
            r => r.DeleteAsync(category),
            Times.Once);
    }

    [Fact]
    public async Task DeleteCategoryAsync_ShouldReturnFalse_WhenCategoryDoesNotExist()
    {
        // Arrange
        _repositoryMock
            .Setup(r => r.GetByIdAsync(99))
            .ReturnsAsync((Category?)null);

        // Act
        var result = await _categoryService.DeleteCategoryAsync(99);

        // Assert
        Assert.False(result);

        _repositoryMock.Verify(
            r => r.DeleteAsync(It.IsAny<Category>()),
            Times.Never);
    }
}
