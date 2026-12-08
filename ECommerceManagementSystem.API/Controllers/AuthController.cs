using ECommerceManagementSystem.API.DTOs.Auth;
using ECommerceManagementSystem.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceManagementSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request)
    {
        try
        {
            var userId = await _authService.RegisterAsync(
                request.Name,
                request.Email,
                request.Password);

            return Ok(new
            {
                message = "Registration successful.",
                userId
            });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }
}