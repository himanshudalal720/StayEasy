using AdminService.Application.Interfaces;
using AdminService.Domain.Entities;
using AdminService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace AdminService.Infrastructure.Repositories;

public class AdminRepository : IAdminRepository
{
    private readonly AdminDbContext _context;
    public AdminRepository(AdminDbContext context) => _context = context;

    public async Task<IEnumerable<AdminUser>> GetAllUsersAsync() =>
        await _context.Users.ToListAsync();

    public async Task<AdminUser?> GetUserByIdAsync(Guid userId) =>
        await _context.Users.FindAsync(userId);

    public async Task UpsertUserAsync(AdminUser user)
    {
        var existing = await _context.Users.FindAsync(user.UserId);
        if (existing == null) await _context.Users.AddAsync(user);
        else _context.Entry(existing).CurrentValues.SetValues(user);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateUserStatusAsync(Guid userId, string status)
    {
        var user = await _context.Users.FindAsync(userId);
        if (user != null) { user.Status = status; await _context.SaveChangesAsync(); }
    }

    public async Task<IEnumerable<AdminBooking>> GetAllBookingsAsync() =>
        await _context.Bookings.OrderByDescending(b => b.CreatedAt).ToListAsync();

    public async Task<AdminBooking?> GetBookingByIdAsync(Guid bookingId) =>
        await _context.Bookings.FindAsync(bookingId);

    public async Task UpsertBookingAsync(AdminBooking booking)
    {
        var existing = await _context.Bookings.FindAsync(booking.BookingId);
        if (existing == null) await _context.Bookings.AddAsync(booking);
        else _context.Entry(existing).CurrentValues.SetValues(booking);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBookingStatusAsync(Guid bookingId, string status)
    {
        var booking = await _context.Bookings.FindAsync(bookingId);
        if (booking != null) { booking.Status = status; await _context.SaveChangesAsync(); }
    }
}
