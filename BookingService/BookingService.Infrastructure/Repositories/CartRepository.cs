using BookingService.Application.Interfaces;
using BookingService.Domain.Entities;
using BookingService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BookingService.Infrastructure.Repositories;

public class CartRepository : ICartRepository
{
    private readonly BookingDbContext _context;
    public CartRepository(BookingDbContext context) => _context = context;

    public async Task<Cart?> GetByUserIdAsync(Guid userId) =>
        await _context.Carts
            .Include(c => c.Items)
            .AsNoTracking()           // always return fresh untracked data
            .FirstOrDefaultAsync(c => c.UserId == userId);

    public async Task AddAsync(Cart cart)
    {
        await _context.Carts.AddAsync(cart);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Cart cart)
    {
        _context.Carts.Update(cart);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid cartId)
    {
        var cart = await _context.Carts.FindAsync(cartId);
        if (cart != null)
        {
            _context.Carts.Remove(cart);
            await _context.SaveChangesAsync();
        }
    }

    // ── Item-level operations ─────────────────────────────────────────────────

    public async Task AddItemAsync(CartItem item)
    {
        // Update cart timestamp
        await _context.Carts
            .Where(c => c.CartId == item.CartId)
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.UpdatedAt, DateTime.UtcNow));

        await _context.CartItems.AddAsync(item);
        await _context.SaveChangesAsync();
    }

    public async Task RemoveItemAsync(Guid cartItemId)
    {
        var item = await _context.CartItems.FindAsync(cartItemId);
        if (item != null)
        {
            _context.CartItems.Remove(item);
            await _context.SaveChangesAsync();
        }
    }

    public async Task ClearItemsAsync(Guid cartId)
    {
        await _context.CartItems
            .Where(i => i.CartId == cartId)
            .ExecuteDeleteAsync();
    }
}
