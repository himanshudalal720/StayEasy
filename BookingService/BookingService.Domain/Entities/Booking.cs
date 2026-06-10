namespace BookingService.Domain.Entities;

public class Booking
{
    public Guid BookingId { get; set; } = Guid.NewGuid();
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }

    // Saga states: Pending | Confirmed | Failed | Cancelled
    public string Status { get; set; } = "Pending";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public ICollection<BookingItem> Items { get; set; } = new List<BookingItem>();
    public GuestDetails? GuestDetails { get; set; }
    public Payment? Payment { get; set; }
}
