
using ECommerceManagementSystem.API.Services.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ECommerceManagementSystem.API.Controllers;

[ApiController]
[Route("api/admin/dashboard")]
[Authorize(Roles = "Admin")]
public class AdminDashboardController : ControllerBase
{
    private readonly IDashboardService _dashboardService;

    public AdminDashboardController(IDashboardService dashboardService)
    {
        _dashboardService = dashboardService;
    }

    [HttpGet("summary")]
    public async Task<IActionResult> GetSummary()
    {
        return Ok(await _dashboardService.GetSummaryAsync());
    }

    [HttpGet("sales")]
    public async Task<IActionResult> GetSales()
    {
        return Ok(await _dashboardService.GetSalesAsync());
    }

    [HttpGet("order-status")]
    public async Task<IActionResult> GetOrderStatusSummary()
    {
        return Ok(
            await _dashboardService.GetOrderStatusSummaryAsync());
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStockReport()
    {
        return Ok(
            await _dashboardService.GetLowStockReportAsync());
    }
}
