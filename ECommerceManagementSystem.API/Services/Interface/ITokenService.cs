using ECommerceManagementSystem.API.Entities;

namespace ECommerceManagementSystem.API.Services.Interfaces;

public interface ITokenService
{
    (string Token, DateTime ExpiresAt) GenerateToken(User user);
}