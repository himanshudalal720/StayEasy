using AdminService.Application.DTOs;
using AdminService.Domain.Entities;
using AutoMapper;

namespace AdminService.Application.Mappings;

public class AdminMappingProfile : Profile
{
    public AdminMappingProfile()
    {
        CreateMap<AdminUser, AdminUserDto>();
        CreateMap<AdminBooking, AdminBookingDto>();
    }
}
