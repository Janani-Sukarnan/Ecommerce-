
using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.DTOs.Auth;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Services.Implementations;
using ECommerceManagementSystem.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class AuthLoginTests
{
    private static ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    private static User CreateCustomer(bool isActive = true)
    {
        return new User
        {
            UserId = 1,
            Name = "Test Customer",
            Email = "testcustomer@example.com",
            PasswordHash = "stored-hash",
            Role = "Customer",
            IsActive = isActive
        };
    }

    [Fact]
    public async Task LoginAsync_ValidCredentials_ShouldReturnAuthResponse()
    {
        using var context = CreateContext();
        context.Users.Add(CreateCustomer());
        await context.SaveChangesAsync();

        var passwordService = new Mock<IPasswordService>();
        passwordService
            .Setup(p => p.VerifyPassword("stored-hash", "Customer@123"))
            .Returns(true);

        var expiresAt = DateTime.UtcNow.AddMinutes(60);
        var tokenService = new Mock<ITokenService>();
        tokenService
            .Setup(t => t.GenerateToken(It.IsAny<User>()))
            .Returns(("test-jwt-token", expiresAt));

        var authService = new AuthService(
            context,
            passwordService.Object,
            tokenService.Object,
            NullLogger<AuthService>.Instance);

        var response = await authService.LoginAsync(new LoginRequest
        {
            Email = " TESTCUSTOMER@example.com ",
            Password = "Customer@123"
        });

        Assert.Equal(1, response.UserId);
        Assert.Equal("Test Customer", response.Name);
        Assert.Equal("testcustomer@example.com", response.Email);
        Assert.Equal("Customer", response.Role);
        Assert.Equal("test-jwt-token", response.Token);
        Assert.Equal(expiresAt, response.ExpiresAt);

        tokenService.Verify(
            t => t.GenerateToken(It.IsAny<User>()), Times.Once);
    }

    [Fact]
    public async Task LoginAsync_InvalidPassword_ShouldThrowUnauthorized()
    {
        using var context = CreateContext();
        context.Users.Add(CreateCustomer());
        await context.SaveChangesAsync();

        var passwordService = new Mock<IPasswordService>();
        passwordService
            .Setup(p => p.VerifyPassword("stored-hash", "WrongPassword"))
            .Returns(false);

        var tokenService = new Mock<ITokenService>();

        var authService = new AuthService(
            context,
            passwordService.Object,
            tokenService.Object,
            NullLogger<AuthService>.Instance);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            authService.LoginAsync(new LoginRequest
            {
                Email = "testcustomer@example.com",
                Password = "WrongPassword"
            }));

        tokenService.Verify(
            t => t.GenerateToken(It.IsAny<User>()), Times.Never);
    }

    [Fact]
    public async Task LoginAsync_InactiveAccount_ShouldThrowUnauthorized()
    {
        using var context = CreateContext();
        context.Users.Add(CreateCustomer(isActive: false));
        await context.SaveChangesAsync();

        var passwordService = new Mock<IPasswordService>();
        var tokenService = new Mock<ITokenService>();

        var authService = new AuthService(
            context,
            passwordService.Object,
            tokenService.Object,
            NullLogger<AuthService>.Instance);

        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            authService.LoginAsync(new LoginRequest
            {
                Email = "testcustomer@example.com",
                Password = "Customer@123"
            }));

        passwordService.Verify(
            p => p.VerifyPassword(It.IsAny<string>(), It.IsAny<string>()),
            Times.Never);

        tokenService.Verify(
            t => t.GenerateToken(It.IsAny<User>()), Times.Never);
    }
}
