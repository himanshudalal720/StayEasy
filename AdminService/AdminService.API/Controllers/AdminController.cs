using AdminService.Application.DTOs;
using AdminService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdminService.API.Controllers;

[ApiController]
[Route("api/admin")]
[Authorize(Roles = "Admin")]
public class AdminController : ControllerBase
{
    private readonly IAdminService _adminService;
    public AdminController(IAdminService adminService) => _adminService = adminService;

    [HttpGet("users")]
    public async Task<IActionResult> GetAllUsers() =>
        Ok(await _adminService.GetAllUsersAsync());

    [HttpPut("users/{id:guid}/status")]
    public async Task<IActionResult> UpdateUserStatus(Guid id, [FromBody] UpdateUserStatusDto dto) =>
        Ok(await _adminService.UpdateUserStatusAsync(id, dto));

    [HttpGet("bookings")]
    public async Task<IActionResult> GetAllBookings() =>
        Ok(await _adminService.GetAllBookingsAsync());

    [HttpPut("bookings/{id:guid}/status")]
    public async Task<IActionResult> UpdateBookingStatus(Guid id, [FromBody] UpdateBookingStatusDto dto) =>
        Ok(await _adminService.UpdateBookingStatusAsync(id, dto));

    [HttpGet("reports/revenue")]
    public async Task<IActionResult> GetRevenueReport() =>
        Ok(await _adminService.GetRevenueReportAsync());
}
