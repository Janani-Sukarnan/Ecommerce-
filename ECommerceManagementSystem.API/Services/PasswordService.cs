using Microsoft.AspNetCore.Identity;
using ECommerceManagementSystem.API.Services.Interfaces;

namespace ECommerceManagementSystem.API.Services.Implementations;

public class PasswordService : IPasswordService
{
    private readonly PasswordHasher<string> _passwordHasher = new();

    public string HashPassword(string password)
    {
        return _passwordHasher.HashPassword("User", password);
    }

    public bool VerifyPassword(string hashedPassword, string providedPassword)
    {
        var result = _passwordHasher.VerifyHashedPassword(
            "User",
            hashedPassword,
            providedPassword
        );

        return result != PasswordVerificationResult.Failed;
    }
}