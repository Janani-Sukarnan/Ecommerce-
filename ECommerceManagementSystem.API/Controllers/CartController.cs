using System.Security.Claims;
using ECommerceManagementSystem.API.DTOs.Cart;
using ECommerceManagementSystem.API.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceManagementSystem.API.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public class CartController : ControllerBase
{
    private readonly ICartService _cartService;

    public CartController(ICartService cartService)
    {
        _cartService = cartService;
    }

    private int GetUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!int.TryParse(userId, out var id))
            throw new UnauthorizedAccessException("Invalid user identity.");

        return id;
    }

    [HttpGet]
    public Task<IActionResult> GetCart()
    => ExecuteAsync(() => _cartService.GetCartAsync(GetUserId()));

    [HttpPost("items")]
    public Task<IActionResult> AddItem(AddCartItemRequest request)
        => ExecuteAsync(() => _cartService.AddItemAsync(GetUserId(), request));

    [HttpPut("items/{cartItemId:int}")]
    public Task<IActionResult> UpdateItem(
        int cartItemId, UpdateCartItemRequest request)
        => ExecuteAsync(() =>
            _cartService.UpdateItemAsync(GetUserId(), cartItemId, request));

    [HttpDelete("items/{cartItemId:int}")]
    public Task<IActionResult> RemoveItem(int cartItemId)
        => ExecuteAsync(() =>
            _cartService.RemoveItemAsync(GetUserId(), cartItemId));
    private async Task<IActionResult> ExecuteAsync(
    Func<Task<CartResponse>> action)
    {
        try
        {
            return Ok(await action());
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }
}
