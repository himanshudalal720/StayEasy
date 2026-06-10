namespace CatalogService.Domain.Entities;

public class RoomType
{
    public Guid RoomTypeId { get; set; } = Guid.NewGuid();
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;       // Standard, Deluxe, Suite
    public string Description { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int MaxOccupancy { get; set; }
    public int TotalRooms { get; set; }
    public bool IsAvailable { get; set; } = true;

    public Hotel Hotel { get; set; } = null!;
    public ICollection<Availability> Availabilities { get; set; } = new List<Availability>();
}
