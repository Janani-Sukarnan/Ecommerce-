using Microsoft.Extensions.Logging.Abstractions;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Repositories.Interface;
using ECommerceManagementSystem.API.Services;
using Moq;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class CategoryDuplicateTests
{
    [Fact]
    public async Task CreateCategoryAsync_DuplicateName_ThrowsInvalidOperationException()
    {
        var repository = new Mock<ICategoryRepository>();

        repository.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<Category>
            {
                new Category
                {
                    CategoryId = 1,
                    CategoryName = "Electronics"
                }
            });

        var service = new CategoryService(
    repository.Object,
    NullLogger<CategoryService>.Instance);

        var duplicate = new Category
        {
            CategoryName = " electronics "
        };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => service.CreateCategoryAsync(duplicate));

        repository.Verify(
            r => r.AddAsync(It.IsAny<Category>()),
            Times.Never);
    }
}
