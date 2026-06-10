namespace CatalogService.Application.DTOs;

public class HotelSearchDto
{
    public string? City { get; set; }
    public string? Country { get; set; }
    public int? MinStars { get; set; }
    public DateTime? CheckIn { get; set; }
    public DateTime? CheckOut { get; set; }
    public int? Guests { get; set; }
}
