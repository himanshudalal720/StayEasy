using System.Security.Cryptography;
using System.Text;
using BookingService.Application.DTOs;
using BookingService.Application.Interfaces;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Razorpay.Api;

namespace BookingService.Infrastructure.Payment;

public class RazorpayService : IRazorpayService
{
    private readonly string _keyId;
    private readonly string _keySecret;
    private readonly ILogger<RazorpayService> _logger;

    public RazorpayService(IConfiguration config, ILogger<RazorpayService> logger)
    {
        _logger    = logger;
        _keyId     = config["RazorpaySettings:KeyId"]     ?? string.Empty;
        _keySecret = config["RazorpaySettings:KeySecret"] ?? string.Empty;
    }

    public Task<RazorpayOrderDto> CreateOrderAsync(Guid bookingId, decimal amount)
    {
        try
        {
            var client = new RazorpayClient(_keyId, _keySecret);

            // Razorpay requires amount in paise (1 INR = 100 paise)
            var amountInPaise = (int)(amount * 100);

            var options = new Dictionary<string, object>
            {
                { "amount",   amountInPaise },
                { "currency", "INR" },
                { "receipt",  $"booking_{bookingId:N}" },
                { "notes",    new Dictionary<string, string>
                    {
                        { "bookingId", bookingId.ToString() }
                    }
                }
            };

            var order   = client.Order.Create(options);
            var orderId = order["id"].ToString()!;

            _logger.LogInformation("Razorpay order created: {OrderId} for booking {BookingId}",
                (string)orderId, (string)bookingId.ToString());

            return Task.FromResult(new RazorpayOrderDto
            {
                RazorpayOrderId = orderId!,
                Amount          = amount,
                Currency        = "INR",
                KeyId           = _keyId,
                BookingId       = bookingId
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to create Razorpay order for booking {BookingId}", bookingId);
            throw new InvalidOperationException($"Payment gateway error: {ex.Message}");
        }
    }

    public Task<bool> VerifyPaymentAsync(RazorpayVerifyDto dto)
    {
        try
        {
            // Razorpay signature verification:
            // HMAC-SHA256(razorpay_order_id + "|" + razorpay_payment_id, key_secret)
            var payload = $"{dto.RazorpayOrderId}|{dto.RazorpayPaymentId}";
            using var hmac = new HMACSHA256(Encoding.UTF8.GetBytes(_keySecret));
            var hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(payload));
            var generatedSignature = BitConverter.ToString(hash).Replace("-", "").ToLower();

            var isValid = generatedSignature == dto.RazorpaySignature;

            if (isValid)
                _logger.LogInformation("Razorpay payment verified: {PaymentId}", dto.RazorpayPaymentId);
            else
                _logger.LogWarning("Razorpay signature mismatch for payment {PaymentId}", dto.RazorpayPaymentId);

            return Task.FromResult(isValid);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Razorpay verification failed");
            return Task.FromResult(false);
        }
    }
}
