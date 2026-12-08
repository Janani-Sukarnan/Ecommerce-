namespace ECommerceManagementSystem.API.Services.Interfaces;

public interface IAuthService
{
    Task<int> RegisterAsync(
        string name,
        string email,
        string password);
}