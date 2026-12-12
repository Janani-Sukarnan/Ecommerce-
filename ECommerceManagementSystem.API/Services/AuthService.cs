
using ECommerceManagementSystem.API.Data;
using ECommerceManagementSystem.API.DTOs.Auth;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ECommerceManagementSystem.API.Services.Implementations;

public class AuthService : IAuthService
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordService _passwordService;
    private readonly ITokenService _tokenService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        ApplicationDbContext context,
        IPasswordService passwordService,
        ITokenService tokenService,
        ILogger<AuthService> logger)
    {
        _context = context;
        _passwordService = passwordService;
        _tokenService = tokenService;
        _logger = logger;
    }

    public async Task<int> RegisterAsync(
        string name,
        string email,
        string password)
    {
        name = name.Trim();
        email = email.Trim().ToLowerInvariant();

        if (await _context.Users.AnyAsync(u => u.Email == email) ||
            await _context.Customers.AnyAsync(c => c.Email == email))
        {
            _logger.LogWarning(
                "Registration rejected because the email is already registered.");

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

        _logger.LogInformation(
            "Customer account registered successfully. UserId: {UserId}",
            user.UserId);

        return user.UserId;
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var email = request.Email.Trim().ToLowerInvariant();

        var user = await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email);

        if (user == null ||
            !user.IsActive ||
            !_passwordService.VerifyPassword(
                user.PasswordHash,
                request.Password))
        {
            _logger.LogWarning(
                "Login attempt failed due to invalid credentials or inactive account.");

            throw new UnauthorizedAccessException(
                "Invalid email or password.");
        }

        var (token, expiresAt) = _tokenService.GenerateToken(user);

        _logger.LogInformation(
            "User logged in successfully. UserId: {UserId}, Role: {Role}",
            user.UserId,
            user.Role);

        return new AuthResponse
        {
            UserId = user.UserId,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            Token = token,
            ExpiresAt = expiresAt
        };
    }
}
