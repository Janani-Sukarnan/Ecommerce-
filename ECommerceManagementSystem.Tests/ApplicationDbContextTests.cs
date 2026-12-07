
using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.Entities;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class ApplicationDbContextTests
{
    [Fact]
    public async Task AddCategory_ShouldSaveCategorySuccessfully()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        // Act
        using (var context = new ApplicationDbContext(options))
        {
            var category = new Category
            {
                CategoryName = "Electronics",
                Description = "Electronic products",
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await context.Categories.AddAsync(category);
            await context.SaveChangesAsync();
        }

        // Assert
        using (var context = new ApplicationDbContext(options))
        {
            var savedCategory = await context.Categories
                .FirstOrDefaultAsync(c => c.CategoryName == "Electronics");

            Assert.NotNull(savedCategory);
            Assert.Equal("Electronics", savedCategory.CategoryName);
            Assert.Equal("Electronic products", savedCategory.Description);
            Assert.True(savedCategory.IsActive);
        }
    }

    [Fact]
    public async Task Categories_ShouldInitiallyBeEmpty()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        // Act
        using var context = new ApplicationDbContext(options);
        var categories = await context.Categories.ToListAsync();

        // Assert
        Assert.Empty(categories);
    }
}
