using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ECommerceManagementSystem.API.Entities;
using ECommerceManagementSystem.API.Services.Implementations;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Xunit;

namespace ECommerceManagementSystem.Tests;

public class TokenServiceTests
{
    private const string Issuer = "ECommerce.Tests";
    private const string Audience = "ECommerce.Tests.Client";

    private static string CreateKey(char character = 'K')
    {
        return Convert.ToBase64String(
            Encoding.UTF8.GetBytes(new string(character, 64)));
    }

    private static IConfiguration CreateConfiguration(string key)
    {
        var settings = new Dictionary<string, string?>
        {
            ["Jwt:Key"] = key,
            ["Jwt:Issuer"] = Issuer,
            ["Jwt:Audience"] = Audience
        };

        return new ConfigurationBuilder()
            .AddInMemoryCollection(settings)
            .Build();
    }

    private static TokenValidationParameters CreateValidationParameters(
        string key)
    {
        return new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = Issuer,
            ValidateAudience = true,
            ValidAudience = Audience,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(
                Convert.FromBase64String(key)),
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero,
            RoleClaimType = ClaimTypes.Role
        };
    }

    [Fact]
    public void GenerateToken_ValidUser_ShouldCreateValidJwt()
    {
        var key = CreateKey();
        var tokenService = new TokenService(CreateConfiguration(key));

        var user = new User
        {
            UserId = 10,
            Name = "Test Admin",
            Email = "admin@example.com",
            Role = "Admin",
            IsActive = true
        };

        var result = tokenService.GenerateToken(user);

        Assert.False(string.IsNullOrWhiteSpace(result.Token));
        Assert.True(result.ExpiresAt > DateTime.UtcNow);

        var handler = new JwtSecurityTokenHandler();
        var principal = handler.ValidateToken(
            result.Token,
            CreateValidationParameters(key),
            out var validatedToken);

        Assert.IsType<JwtSecurityToken>(validatedToken);
        Assert.Equal("10", principal.FindFirst(ClaimTypes.NameIdentifier)?.Value);
        Assert.Equal("Test Admin", principal.Identity?.Name);
        Assert.Equal("admin@example.com", principal.FindFirst(ClaimTypes.Email)?.Value);
        Assert.Equal("Admin", principal.FindFirst(ClaimTypes.Role)?.Value);
    }

    [Fact]
    public void ValidateToken_InvalidSigningKey_ShouldThrow()
    {
        var tokenService = new TokenService(CreateConfiguration(CreateKey()));

        var user = new User
        {
            UserId = 11,
            Name = "Test Customer",
            Email = "customer@example.com",
            Role = "Customer",
            IsActive = true
        };

        var result = tokenService.GenerateToken(user);
        var handler = new JwtSecurityTokenHandler();

        Assert.ThrowsAny<SecurityTokenException>(() =>
            handler.ValidateToken(
                result.Token,
                CreateValidationParameters(CreateKey('Z')),
                out _));
    }

    [Fact]
    public void ValidateToken_ExpiredToken_ShouldThrow()
    {
        var key = CreateKey();
        var signingKey = new SymmetricSecurityKey(
            Convert.FromBase64String(key));

        var credentials = new SigningCredentials(
            signingKey, SecurityAlgorithms.HmacSha256);

        var now = DateTime.UtcNow;

        var expiredJwt = new JwtSecurityToken(
            issuer: Issuer,
            audience: Audience,
            claims: new[]
            {
                new Claim(ClaimTypes.NameIdentifier, "12"),
                new Claim(ClaimTypes.Name, "Expired User"),
                new Claim(ClaimTypes.Role, "Customer")
            },
            notBefore: now.AddMinutes(-20),
            expires: now.AddMinutes(-10),
            signingCredentials: credentials);

        var expiredToken = new JwtSecurityTokenHandler()
            .WriteToken(expiredJwt);

        var handler = new JwtSecurityTokenHandler();

        Assert.Throws<SecurityTokenExpiredException>(() =>
            handler.ValidateToken(
                expiredToken,
                CreateValidationParameters(key),
                out _));
    }
}
