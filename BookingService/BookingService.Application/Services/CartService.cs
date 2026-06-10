using AutoMapper;
using BookingService.Application.DTOs;
using BookingService.Application.Interfaces;
using BookingService.Domain.Entities;

namespace BookingService.Application.Services;

public class CartService : ICartService
{
    private readonly ICartRepository _cartRepo;
    private readonly IMapper _mapper;

    public CartService(ICartRepository cartRepo, IMapper mapper)
    {
        _cartRepo = cartRepo;
        _mapper   = mapper;
    }

    public async Task<CartDto> GetCartAsync(Guid userId)
    {
        var cart = await _cartRepo.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _cartRepo.AddAsync(cart);
        }
        return _mapper.Map<CartDto>(cart);
    }

    public async Task<CartDto> AddToCartAsync(Guid userId, AddToCartDto dto)
    {
        var cart = await _cartRepo.GetByUserIdAsync(userId);
        if (cart == null)
        {
            cart = new Cart { UserId = userId };
            await _cartRepo.AddAsync(cart);
            // Re-fetch to get tracked entity
            cart = await _cartRepo.GetByUserIdAsync(userId)!;
        }

        var item = new CartItem
        {
            CartItemId    = Guid.NewGuid(),
            CartId        = cart!.CartId,
            HotelId       = dto.HotelId,
            RoomTypeId    = dto.RoomTypeId,
            HotelName     = dto.HotelName,
            RoomTypeName  = dto.RoomTypeName,
            CheckIn       = dto.CheckIn,
            CheckOut      = dto.CheckOut,
            Guests        = dto.Guests,
            PricePerNight = dto.PricePerNight
        };

        await _cartRepo.AddItemAsync(item);

        // Re-fetch fresh cart with all items
        var updated = await _cartRepo.GetByUserIdAsync(userId);
        return _mapper.Map<CartDto>(updated!);
    }

    public async Task<CartDto> RemoveFromCartAsync(Guid userId, Guid cartItemId)
    {
        var cart = await _cartRepo.GetByUserIdAsync(userId)
            ?? throw new KeyNotFoundException("Cart not found.");

        var item = cart.Items.FirstOrDefault(i => i.CartItemId == cartItemId)
            ?? throw new KeyNotFoundException("Cart item not found.");

        await _cartRepo.RemoveItemAsync(cartItemId);

        var updated = await _cartRepo.GetByUserIdAsync(userId);
        return _mapper.Map<CartDto>(updated!);
    }

    public async Task ClearCartAsync(Guid userId)
    {
        var cart = await _cartRepo.GetByUserIdAsync(userId);
        if (cart != null)
            await _cartRepo.ClearItemsAsync(cart.CartId);
    }
}
