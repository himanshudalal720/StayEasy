namespace BookingService.Domain.Entities;

public class Payment
{
    public Guid PaymentId { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = "Pending";   // Pending | Success | Failed
    public string Method { get; set; } = "Simulated"; // Simulated | Card | UPI
    public string? TransactionId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ProcessedAt { get; set; }

    public Booking Booking { get; set; } = null!;
}
