using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.DTOs.Auth;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerceManagementSystem.API.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordService _passwordService;

    public AuthService(
        ApplicationDbContext context,
        IPasswordService passwordService)
    {
        _context = context;
        _passwordService = passwordService;
    }

    public async Task<int> RegisterAsync(
        string name,
        string email,
        string password)
    {
        name = name.Trim();
        email = email.Trim().ToLowerInvariant();

        // Check both tables for duplicate email.
        if (await _context.Users.AnyAsync(u => u.Email == email) ||
            await _context.Customers.AnyAsync(c => c.Email == email))
        {
            throw new InvalidOperationException(
                "An account with this email already exists.");
        }

        var passwordHash = _passwordService.HashPassword(password);

        var nameParts = name.Split(
            ' ',
            2,
            StringSplitOptions.RemoveEmptyEntries);

        var firstName = nameParts[0];
        var lastName = nameParts.Length > 1 ? nameParts[1] : string.Empty;

        await using var transaction =
            await _context.Database.BeginTransactionAsync();

        var user = new User
        {
            Name = name,
            Email = email,
            PasswordHash = passwordHash,
            Role = "Customer",
            IsActive = true
        };

        _context.Users.Add(user);

        var customer = new Customer
        {
            FirstName = firstName,
            LastName = lastName,
            Email = email,
            PasswordHash = passwordHash,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Customers.Add(customer);

        await _context.SaveChangesAsync();
        await transaction.CommitAsync();

        return user.UserId;
    }
}