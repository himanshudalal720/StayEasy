namespace SharedKernel.Events;

public class BookingCancelledEvent
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public string Reason { get; set; } = string.Empty;
    public DateTime CancelledAt { get; set; } = DateTime.UtcNow;
}
