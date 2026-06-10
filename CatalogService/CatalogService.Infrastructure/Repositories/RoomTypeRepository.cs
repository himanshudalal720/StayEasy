using CatalogService.Application.Interfaces;
using CatalogService.Domain.Entities;
using CatalogService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CatalogService.Infrastructure.Repositories;

public class RoomTypeRepository : IRoomTypeRepository
{
    private readonly CatalogDbContext _context;
    public RoomTypeRepository(CatalogDbContext context) => _context = context;

    public async Task<IEnumerable<RoomType>> GetByHotelIdAsync(Guid hotelId) =>
        await _context.RoomTypes.Where(r => r.HotelId == hotelId).ToListAsync();

    public async Task<RoomType?> GetByIdAsync(Guid roomTypeId) =>
        await _context.RoomTypes.FindAsync(roomTypeId);

    public async Task AddAsync(RoomType roomType)
    {
        await _context.RoomTypes.AddAsync(roomType);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(RoomType roomType)
    {
        _context.RoomTypes.Update(roomType);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(Guid roomTypeId)
    {
        var room = await _context.RoomTypes.FindAsync(roomTypeId);
        if (room != null)
        {
            _context.RoomTypes.Remove(room);
            await _context.SaveChangesAsync();
        }
    }
}
