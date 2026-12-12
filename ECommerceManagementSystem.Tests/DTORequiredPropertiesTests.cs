using System.Text.Json;
using ECommerceManagementSystem.API.DTOs.Product;
using ECommerceManagementSystem.API.DTOs.Category;

namespace ECommerceManagementSystem.Tests;

public class DTORequiredPropertiesTests
{
    private static readonly JsonSerializerOptions JsonOptions =
        new(JsonSerializerDefaults.Web);

    [Fact]
    public void CreateProduct_MissingStockQuantity_ThrowsJsonException()
    {
        const string json = """
        {
            "productName": "Test Product",
            "sku": "TEST-001",
            "price": 100,
            "categoryId": 1
        }
        """;

        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<CreateProductRequest>(json, JsonOptions));
    }

    [Fact]
    public void CreateProduct_StockQuantityZero_IsAccepted()
    {
        const string json = """
        {
            "productName": "Test Product",
            "sku": "TEST-001",
            "price": 100,
            "stockQuantity": 0,
            "categoryId": 1
        }
        """;

        var request = JsonSerializer.Deserialize<CreateProductRequest>(
            json, JsonOptions);

        Assert.NotNull(request);
        Assert.Equal(0, request.StockQuantity);
    }

    [Fact]
    public void UpdateProduct_MissingRequiredProperties_ThrowsJsonException()
    {
        const string json = """
        {
            "productName": "Test Product",
            "sku": "TEST-001",
            "price": 100,
            "categoryId": 1
        }
        """;

        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<UpdateProductRequest>(json, JsonOptions));
    }

    [Fact]
    public void UpdateProduct_IsActiveFalseAndStockZero_AreAccepted()
    {
        const string json = """
        {
            "productName": "Test Product",
            "sku": "TEST-001",
            "price": 100,
            "stockQuantity": 0,
            "categoryId": 1,
            "isActive": false
        }
        """;

        var request = JsonSerializer.Deserialize<UpdateProductRequest>(
            json, JsonOptions);

        Assert.NotNull(request);
        Assert.Equal(0, request.StockQuantity);
        Assert.False(request.IsActive);
    }

    [Fact]
    public void UpdateCategory_MissingIsActive_ThrowsJsonException()
    {
        const string json = """
        {
            "categoryName": "Electronics",
            "description": "Electronic products"
        }
        """;

        Assert.Throws<JsonException>(() =>
            JsonSerializer.Deserialize<UpdateCategoryRequest>(json, JsonOptions));
    }

    [Fact]
    public void UpdateCategory_IsActiveFalse_IsAccepted()
    {
        const string json = """
        {
            "categoryName": "Electronics",
            "description": "Electronic products",
            "isActive": false
        }
        """;

        var request = JsonSerializer.Deserialize<UpdateCategoryRequest>(
            json, JsonOptions);

        Assert.NotNull(request);
        Assert.False(request.IsActive);
    }
}