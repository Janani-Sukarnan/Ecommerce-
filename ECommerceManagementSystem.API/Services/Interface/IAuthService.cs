using ECommerceManagementSystem.API.DTOs.Auth;

namespace ECommerceManagementSystem.API.Services.Interfaces;

public interface IAuthService
{
    Task<int> RegisterAsync(string name, string email, string password);

    Task<AuthResponse> LoginAsync(LoginRequest request);
}