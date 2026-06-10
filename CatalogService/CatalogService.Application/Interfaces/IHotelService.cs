using CatalogService.Application.DTOs;

namespace CatalogService.Application.Interfaces;

public interface IHotelService
{
    Task<IEnumerable<HotelDto>> GetAllHotelsAsync();
    Task<HotelDto> GetHotelByIdAsync(Guid hotelId);
    Task<IEnumerable<HotelDto>> SearchHotelsAsync(HotelSearchDto filter);
    Task<IEnumerable<RoomTypeDto>> GetAvailableRoomsAsync(Guid hotelId, DateTime checkIn, DateTime checkOut, int guests);
    Task<HotelDto> CreateHotelAsync(CreateHotelDto dto);
    Task<HotelDto> UpdateHotelAsync(Guid hotelId, UpdateHotelDto dto);
    Task DeleteHotelAsync(Guid hotelId);
    Task<RoomTypeDto> AddRoomTypeAsync(CreateRoomTypeDto dto);
    Task<AmenityDto> AddAmenityAsync(CreateAmenityDto dto);
}
