namespace AdminService.Domain.Entities;

/// <summary>
/// Read-model projection of Booking Service bookings, synced via RabbitMQ events.
/// </summary>
public class AdminBooking
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public Guid HotelId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public DateTime CreatedAt { get; set; }
}
