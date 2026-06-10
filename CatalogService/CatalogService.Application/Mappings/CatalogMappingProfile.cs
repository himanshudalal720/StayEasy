using AutoMapper;
using CatalogService.Application.DTOs;
using CatalogService.Domain.Entities;

namespace CatalogService.Application.Mappings;

public class CatalogMappingProfile : Profile
{
    public CatalogMappingProfile()
    {
        CreateMap<Hotel, HotelDto>();
        CreateMap<CreateHotelDto, Hotel>();
        CreateMap<UpdateHotelDto, Hotel>();
        CreateMap<RoomType, RoomTypeDto>();
        CreateMap<CreateRoomTypeDto, RoomType>();
        CreateMap<Amenity, AmenityDto>();
        CreateMap<CreateAmenityDto, Amenity>();
    }
}
