namespace CatalogService.Domain.Entities;

public class Amenity
{
    public Guid AmenityId { get; set; } = Guid.NewGuid();
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;  // WiFi, Pool, Gym, etc.

    public Hotel Hotel { get; set; } = null!;
}
