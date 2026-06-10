using CatalogService.Application.DTOs;
using CatalogService.Application.Interfaces;
using CatalogService.Domain.Entities;
using CatalogService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Infrastructure.Repositories;

public class HotelRepository : IHotelRepository
{
    private readonly CatalogDbContext _context;
    public HotelRepository(CatalogDbContext context) => _context = context;

    public async Task<IEnumerable<Hotel>> GetAllAsync() =>
        await _context.Hotels
            .Include(h => h.RoomTypes)
            .Include(h => h.Amenities)
            .Where(h => h.IsActive)
            .ToListAsync();

    public async Task<Hotel?> GetByIdAsync(Guid hotelId) =>
        await _context.Hotels
            .Include(h => h.RoomTypes)
            .Include(h => h.Amenities)
            .FirstOrDefaultAsync(h => h.HotelId == hotelId);

    public async Task<IEnumerable<Hotel>> SearchAsync(HotelSearchDto filter)
    {
        var query = _context.Hotels
            .Include(h => h.RoomTypes)
            .Include(h => h.Amenities)
            .Where(h => h.IsActive)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.City))
            query = query.Where(h => h.City.Contains(filter.City));

        if (!string.IsNullOrWhiteSpace(filter.Country))
            query = query.Where(h => h.Country.Contains(filter.Country));

        if (filter.MinStars.HasValue)
            query = query.Where(h => h.StarRating >= filter.MinStars.Value);

        return await query.ToListAsync();
    }

    public async Task AddAsync(Hotel hotel)
    {
        await _context.Hotels.AddAsync(hotel);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Hotel hotel)
    {
        _context.Hotels.Update(hotel);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid hotelId)
    {
        var hotel = await _context.Hotels.FindAsync(hotelId);
        if (hotel != null)
        {
            hotel.IsActive = false;
            await _context.SaveChangesAsync();
        }
    }
}
