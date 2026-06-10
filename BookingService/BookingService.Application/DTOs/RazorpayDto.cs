namespace BookingService.Application.DTOs;

/// <summary>Returned to frontend to open Razorpay checkout modal</summary>
public class RazorpayOrderDto
{
    public string RazorpayOrderId { get; set; } = string.Empty;
    public decimal Amount { get; set; }          // in INR (not paise)
    public string Currency { get; set; } = "INR";
    public string KeyId { get; set; } = string.Empty;
    public Guid BookingId { get; set; }
}

/// <summary>Sent from frontend after Razorpay payment completes</summary>
public class RazorpayVerifyDto
{
    public Guid BookingId { get; set; }
    public string RazorpayOrderId { get; set; } = string.Empty;
    public string RazorpayPaymentId { get; set; } = string.Empty;
    public string RazorpaySignature { get; set; } = string.Empty;
}
