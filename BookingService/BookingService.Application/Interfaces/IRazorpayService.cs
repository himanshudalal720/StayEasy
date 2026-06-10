using BookingService.Application.DTOs;

namespace BookingService.Application.Interfaces;

public interface IRazorpayService
{
    /// <summary>Create a Razorpay order and return details for frontend checkout modal</summary>
    Task<RazorpayOrderDto> CreateOrderAsync(Guid bookingId, decimal amount);

    /// <summary>Verify the payment signature returned by Razorpay after payment</summary>
    Task<bool> VerifyPaymentAsync(RazorpayVerifyDto dto);
}
