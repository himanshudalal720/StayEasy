namespace BookingService.Domain.Entities;

public class CartItem
{
    public Guid CartItemId { get; set; } = Guid.NewGuid();
    public Guid CartId { get; set; }
    public Guid HotelId { get; set; }
    public Guid RoomTypeId { get; set; }
    public string HotelName { get; set; } = string.Empty;
    public string RoomTypeName { get; set; } = string.Empty;
    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }
    public int Guests { get; set; }
    public decimal PricePerNight { get; set; }
    public int Nights => (CheckOut - CheckIn).Days;
    public decimal TotalPrice => PricePerNight * Nights;

    public Cart Cart { get; set; } = null!;
}
