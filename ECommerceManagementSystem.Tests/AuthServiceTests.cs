
using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Services.Implementations;
using ECommerceManagementSystem.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class AuthServiceTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .ConfigureWarnings(w =>
                w.Ignore(InMemoryEventId.TransactionIgnoredWarning))
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task RegisterAsync_ValidCustomer_ShouldCreateUserAndCustomer()
    {
        using var context = CreateContext();

        var passwordService = new Mock<IPasswordService>();
        passwordService
            .Setup(p => p.HashPassword("Customer@123"))
            .Returns("hashed-password");

        var tokenService = new Mock<ITokenService>();

        var authService = new AuthService(
            context,
            passwordService.Object,
            tokenService.Object,
            NullLogger<ECommerceManagementSystem.API.Services.Implementations.AuthService>.Instance);

        var userId = await authService.RegisterAsync(
            "Test Customer",
            " TESTCUSTOMER@example.com ",
            "Customer@123");

        var user = await context.Users.SingleAsync();
        var customer = await context.Customers.SingleAsync();

        Assert.Equal(userId, user.UserId);
        Assert.Equal("Test Customer", user.Name);
        Assert.Equal("testcustomer@example.com", user.Email);
        Assert.Equal("Customer", user.Role);
        Assert.Equal("hashed-password", user.PasswordHash);

        Assert.Equal("Test", customer.FirstName);
        Assert.Equal("Customer", customer.LastName);
        Assert.Equal(user.Email, customer.Email);
        Assert.Equal("hashed-password", customer.PasswordHash);

        passwordService.Verify(
            p => p.HashPassword("Customer@123"), Times.Once);
    }

    [Fact]
    public async Task RegisterAsync_DuplicateEmail_ShouldThrowException()
    {
        using var context = CreateContext();

        context.Users.Add(new User
        {
            Name = "Existing Customer",
            Email = "existing@example.com",
            PasswordHash = "existing-hash",
            Role = "Customer",
            IsActive = true
        });

        await context.SaveChangesAsync();

        var passwordService = new Mock<IPasswordService>();
        var tokenService = new Mock<ITokenService>();

        var authService = new AuthService(
            context,
            passwordService.Object,
            tokenService.Object,
            NullLogger<ECommerceManagementSystem.API.Services.Implementations.AuthService>.Instance);

        await Assert.ThrowsAsync<InvalidOperationException>(() =>
            authService.RegisterAsync(
                "Another Customer",
                "EXISTING@example.com",
                "Customer@123"));

        Assert.Single(context.Users);
        Assert.Empty(context.Customers);

        passwordService.Verify(
            p => p.HashPassword(It.IsAny<string>()), Times.Never);
    }
}
