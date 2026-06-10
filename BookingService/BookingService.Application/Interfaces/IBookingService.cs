using BookingService.Application.DTOs;

namespace BookingService.Application.Interfaces;

public interface IBookingService
{
    /// <summary>Step 1: Create booking + Razorpay order. Returns order details for frontend.</summary>
    Task<RazorpayOrderDto> InitiateCheckoutAsync(Guid userId, string userEmail, CheckoutDto dto);

    /// <summary>Step 2: Verify Razorpay signature and confirm booking.</summary>
    Task<BookingDto> ConfirmPaymentAsync(Guid userId, RazorpayVerifyDto dto);

    Task<BookingDto> GetBookingAsync(Guid bookingId);
    Task<IEnumerable<BookingDto>> GetUserBookingsAsync(Guid userId);
    Task<BookingDto> CancelBookingAsync(Guid bookingId, Guid userId);
}
