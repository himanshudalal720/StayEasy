namespace BookingService.Application.DTOs;

public class BookingDto
{
    public Guid BookingId { get; set; }
    public Guid UserId { get; set; }
    public string UserEmail { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public List<BookingItemDto> Items { get; set; } = new();
    public GuestDetailsDto? GuestDetails { get; set; }
    public PaymentDto? Payment { get; set; }
}

public class BookingItemDto
{
    public Guid BookingItemId { get; set; }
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
}

public class GuestDetailsDto
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? SpecialRequests { get; set; }
}

public class PaymentDto
{
    public Guid PaymentId { get; set; }
    public decimal Amount { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Method { get; set; } = string.Empty;
    public string? TransactionId { get; set; }
    public DateTime? ProcessedAt { get; set; }
}

public class CheckoutDto
{
    public GuestDetailsDto GuestDetails { get; set; } = new();
    /// <summary>Simulated | Razorpay</summary>
    public string PaymentMethod { get; set; } = "Razorpay";
}
