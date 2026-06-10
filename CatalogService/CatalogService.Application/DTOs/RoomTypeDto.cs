namespace CatalogService.Application.DTOs;

public class RoomTypeDto
{
    public Guid RoomTypeId { get; set; }
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int MaxOccupancy { get; set; }
    public int TotalRooms { get; set; }
    public bool IsAvailable { get; set; }
}

public class CreateRoomTypeDto
{
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal PricePerNight { get; set; }
    public int MaxOccupancy { get; set; }
    public int TotalRooms { get; set; }
}
