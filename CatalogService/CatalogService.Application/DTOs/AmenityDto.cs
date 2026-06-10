namespace CatalogService.Application.DTOs;

public class AmenityDto
{
    public Guid AmenityId { get; set; }
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreateAmenityDto
{
    public Guid HotelId { get; set; }
    public string Name { get; set; } = string.Empty;
}
