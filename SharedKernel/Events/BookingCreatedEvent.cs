namespace SharedKernel.Events;

public class BookingCreatedEvent
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public Guid HotelId { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
