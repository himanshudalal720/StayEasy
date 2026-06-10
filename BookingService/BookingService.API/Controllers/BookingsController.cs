using System.Security.Claims;
using BookingService.Application.DTOs;
using BookingService.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BookingService.API.Controllers;

[ApiController]
[Route("api/bookings")]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingService _bookingService;
    public BookingsController(IBookingService bookingService) => _bookingService = bookingService;

    /// <summary>
    /// Step 1: Create booking + Razorpay order.
    /// Returns Razorpay order details for the frontend to open the payment modal.
    /// </summary>
    [HttpPost("initiate")]
    public async Task<IActionResult> Initiate([FromBody] CheckoutDto dto)
    {
        var userId    = GetUserId();
        var userEmail = User.FindFirstValue("email") ?? User.FindFirstValue(ClaimTypes.Email) ?? string.Empty;
        var order     = await _bookingService.InitiateCheckoutAsync(userId, userEmail, dto);
        return Ok(order);
    }

    /// <summary>
    /// Step 2: Verify Razorpay payment signature and confirm booking.
    /// Called after user completes payment in Razorpay modal.
    /// </summary>
    [HttpPost("confirm-payment")]
    public async Task<IActionResult> ConfirmPayment([FromBody] RazorpayVerifyDto dto)
    {
        var userId  = GetUserId();
        var booking = await _bookingService.ConfirmPaymentAsync(userId, dto);
        return Ok(booking);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetBooking(Guid id) =>
        Ok(await _bookingService.GetBookingAsync(id));

    [HttpGet("my")]
    public async Task<IActionResult> GetMyBookings() =>
        Ok(await _bookingService.GetUserBookingsAsync(GetUserId()));

    [HttpPut("{id:guid}/cancel")]
    public async Task<IActionResult> Cancel(Guid id) =>
        Ok(await _bookingService.CancelBookingAsync(id, GetUserId()));

    private Guid GetUserId()
    {
        var sub = User.FindFirstValue("sub")
               ?? User.FindFirstValue(ClaimTypes.NameIdentifier)
               ?? throw new UnauthorizedAccessException("User ID not found in token.");
        return Guid.Parse(sub);
    }
}
