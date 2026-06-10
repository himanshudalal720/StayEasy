using BookingService.Application.DTOs;

namespace BookingService.Application.Interfaces;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId);
    Task<CartDto> AddToCartAsync(Guid userId, AddToCartDto dto);
    Task<CartDto> RemoveFromCartAsync(Guid userId, Guid cartItemId);
    Task ClearCartAsync(Guid userId);
}
