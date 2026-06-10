using AutoMapper;
using BookingService.Application.DTOs;
using BookingService.Domain.Entities;

namespace BookingService.Application.Mappings;

public class BookingMappingProfile : Profile
{
    public BookingMappingProfile()
    {
        CreateMap<Cart, CartDto>();
        CreateMap<CartItem, CartItemDto>()
            .ForMember(d => d.Nights, o => o.MapFrom(s => (s.CheckOut - s.CheckIn).Days))
            .ForMember(d => d.TotalPrice, o => o.MapFrom(s => s.PricePerNight * (s.CheckOut - s.CheckIn).Days));
        CreateMap<Booking, BookingDto>();
        CreateMap<BookingItem, BookingItemDto>();
        CreateMap<GuestDetails, GuestDetailsDto>();
        CreateMap<GuestDetailsDto, GuestDetails>();
        CreateMap<Payment, PaymentDto>();
    }
}
