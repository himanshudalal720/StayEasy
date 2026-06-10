using AutoMapper;
using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Domain.Entities;

namespace CatalogService.Application.Services;

public class HotelService : IHotelService
{
    private readonly IHotelRepository _hotelRepo;
    private readonly IRoomTypeRepository _roomTypeRepo;
    private readonly IMapper _mapper;

    public HotelService(IHotelRepository hotelRepo, IRoomTypeRepository roomTypeRepo, IMapper mapper)
    {
        _hotelRepo = hotelRepo;
        _roomTypeRepo = roomTypeRepo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<HotelDto>> GetAllHotelsAsync()
    {
        var hotels = await _hotelRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<HotelDto>>(hotels);
    }

    public async Task<HotelDto> GetHotelByIdAsync(Guid hotelId)
    {
        var hotel = await _hotelRepo.GetByIdAsync(hotelId)
            ?? throw new KeyNotFoundException($"Hotel {hotelId} not found.");
        return _mapper.Map<HotelDto>(hotel);
    }

    public async Task<IEnumerable<HotelDto>> SearchHotelsAsync(HotelSearchDto filter)
    {
        var hotels = await _hotelRepo.SearchAsync(filter);
        return _mapper.Map<IEnumerable<HotelDto>>(hotels);
    }

    public async Task<IEnumerable<RoomTypeDto>> GetAvailableRoomsAsync(Guid hotelId, DateTime checkIn, DateTime checkOut, int guests)
    {
        var rooms = await _roomTypeRepo.GetByHotelIdAsync(hotelId);
        var available = rooms.Where(r => r.IsAvailable && r.MaxOccupancy >= guests);
        return _mapper.Map<IEnumerable<RoomTypeDto>>(available);
    }

    public async Task<HotelDto> CreateHotelAsync(CreateHotelDto dto)
    {
        var hotel = _mapper.Map<Hotel>(dto);
        await _hotelRepo.AddAsync(hotel);
        return _mapper.Map<HotelDto>(hotel);
    }

    public async Task<HotelDto> UpdateHotelAsync(Guid hotelId, UpdateHotelDto dto)
    {
        var hotel = await _hotelRepo.GetByIdAsync(hotelId)
            ?? throw new KeyNotFoundException($"Hotel {hotelId} not found.");
        _mapper.Map(dto, hotel);
        await _hotelRepo.UpdateAsync(hotel);
        return _mapper.Map<HotelDto>(hotel);
    }

    public async Task DeleteHotelAsync(Guid hotelId)
    {
        var hotel = await _hotelRepo.GetByIdAsync(hotelId)
            ?? throw new KeyNotFoundException($"Hotel {hotelId} not found.");
        await _hotelRepo.DeleteAsync(hotelId);
    }

    public async Task<RoomTypeDto> AddRoomTypeAsync(CreateRoomTypeDto dto)
    {
        var roomType = _mapper.Map<RoomType>(dto);
        await _roomTypeRepo.AddAsync(roomType);
        return _mapper.Map<RoomTypeDto>(roomType);
    }

    public async Task<AmenityDto> AddAmenityAsync(CreateAmenityDto dto)
    {
        var hotel = await _hotelRepo.GetByIdAsync(dto.HotelId)
            ?? throw new KeyNotFoundException($"Hotel {dto.HotelId} not found.");

        var amenity = new Amenity { HotelId = dto.HotelId, Name = dto.Name };
        hotel.Amenities.Add(amenity);
        await _hotelRepo.UpdateAsync(hotel);
        return _mapper.Map<AmenityDto>(amenity);
    }
}
