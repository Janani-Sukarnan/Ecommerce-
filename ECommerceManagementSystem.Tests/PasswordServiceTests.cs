using ECommerceManagementSystem.API.Services.Implementations;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class PasswordServiceTests
{
    private readonly PasswordService _passwordService = new();

    [Fact]
    public void HashPassword_ShouldReturnHashedPassword()
    {
        var password = "Customer@123";

        var hashedPassword = _passwordService.HashPassword(password);

        Assert.NotNull(hashedPassword);
        Assert.NotEqual(password, hashedPassword);
    }

    [Fact]
    public void VerifyPassword_CorrectPassword_ShouldReturnTrue()
    {
        var password = "Customer@123";
        var hashedPassword = _passwordService.HashPassword(password);

        var result = _passwordService.VerifyPassword(
            hashedPassword, password);

        Assert.True(result);
    }

    [Fact]
    public void VerifyPassword_IncorrectPassword_ShouldReturnFalse()
    {
        var hashedPassword =
            _passwordService.HashPassword("Customer@123");

        var result = _passwordService.VerifyPassword(
            hashedPassword, "WrongPassword@123");

        Assert.False(result);
    }

    [Fact]
    public void HashPassword_SamePassword_ShouldGenerateDifferentHashes()
    {
        var password = "Customer@123";

        var firstHash = _passwordService.HashPassword(password);
        var secondHash = _passwordService.HashPassword(password);

        Assert.NotEqual(firstHash, secondHash);
        Assert.True(_passwordService.VerifyPassword(firstHash, password));
        Assert.True(_passwordService.VerifyPassword(secondHash, password));
    }
}
