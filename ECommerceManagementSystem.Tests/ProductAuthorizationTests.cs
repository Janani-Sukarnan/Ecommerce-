using System.Reflection;
using System.Security.Claims;
using ECommerceManagementSystem.API.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ECommerceManagementSystem.Tests;

public class ProductAuthorizationTests
{
    [Theory]
    [InlineData(nameof(ProductController.CreateProduct))]
    [InlineData(nameof(ProductController.UpdateProduct))]
    [InlineData(nameof(ProductController.DeleteProduct))]
    public async Task ProductManagement_AdminOnlyActions_ShouldAllowAdminAndRejectCustomer(
        string actionName)
    {
        // Arrange: inspect the authorization attribute on the controller action.
        var method = typeof(ProductController).GetMethod(actionName);

        Assert.NotNull(method);

        var authorizeAttribute = method!.GetCustomAttribute<AuthorizeAttribute>();

        Assert.NotNull(authorizeAttribute);
        Assert.Equal("Admin", authorizeAttribute!.Roles);

        var policy = new AuthorizationPolicyBuilder()
            .RequireRole(authorizeAttribute.Roles!)
            .Build();

        var services = new ServiceCollection();
        services.AddLogging();
        services.AddAuthorization();

        using var serviceProvider = services.BuildServiceProvider();
        var authorizationService =
            serviceProvider.GetRequiredService<IAuthorizationService>();

        var admin = new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.Name, "admin"),
                new Claim(ClaimTypes.Role, "Admin")
            },
            authenticationType: "Test"));

        var customer = new ClaimsPrincipal(new ClaimsIdentity(
            new[]
            {
                new Claim(ClaimTypes.Name, "customer"),
                new Claim(ClaimTypes.Role, "Customer")
            },
            authenticationType: "Test"));

        // Act
        var adminResult = await authorizationService.AuthorizeAsync(
            admin, resource: null, policy);

        var customerResult = await authorizationService.AuthorizeAsync(
            customer, resource: null, policy);

        // Assert
        Assert.True(adminResult.Succeeded);
        Assert.False(customerResult.Succeeded);
    }
}
