namespace BookingService.Domain.Entities;

public class GuestDetails
{
    public Guid GuestDetailsId { get; set; } = Guid.NewGuid();
    public Guid BookingId { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string? SpecialRequests { get; set; }

    public Booking Booking { get; set; } = null!;
}
