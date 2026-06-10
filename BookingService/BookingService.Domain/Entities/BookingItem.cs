namespace BookingService.Domain.Entities;

public class BookingItem
{
    public Guid BookingItemId { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public Guid HotelId { get; set; }
    public Guid RoomTypeId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int Guests { get; set; }
    public decimal PricePerNight { get; set; }
    public int Nights { get; set; }
    public decimal TotalPrice { get; set; }

    public Booking Booking { get; set; } = null!;
}
