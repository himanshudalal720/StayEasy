namespace CatalogService.Domain.Entities;

public class Availability
{
    public Guid AvailabilityId { get; set; } = Guid.NewGuid();
    public Guid RoomTypeId { get; set; }
    public DateTime Date { get; set; }
    public int AvailableRooms { get; set; }

    public RoomType RoomType { get; set; } = null!;
}
