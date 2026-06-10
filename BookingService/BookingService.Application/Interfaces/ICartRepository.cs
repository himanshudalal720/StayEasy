using BookingService.Domain.Entities;

namespace BookingService.Application.Interfaces;

public interface ICartRepository
{
    Task<Cart?> GetByUserIdAsync(Guid userId);
    Task AddAsync(Cart cart);
    Task UpdateAsync(Cart cart);
    Task DeleteAsync(Guid cartId);

    // Item-level operations (avoids EF tracking conflicts)
    Task AddItemAsync(CartItem item);
    Task RemoveItemAsync(Guid cartItemId);
    Task ClearItemsAsync(Guid cartId);
}
