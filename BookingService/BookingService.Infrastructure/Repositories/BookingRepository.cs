using BookingService.Application.Interfaces;
using BookingService.Domain.Entities;
using BookingService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using DomainPayment = BookingService.Domain.Entities.Payment;

namespace BookingService.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly BookingDbContext _context;
    public BookingRepository(BookingDbContext context) => _context = context;

    public async Task<Booking?> GetByIdAsync(Guid bookingId) =>
        await _context.Bookings
            .Include(b => b.Items)
            .Include(b => b.GuestDetails)
            .Include(b => b.Payment)
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.BookingId == bookingId);

    public async Task<IEnumerable<Booking>> GetByUserIdAsync(Guid userId) =>
        await _context.Bookings
            .Include(b => b.Items)
            .Include(b => b.GuestDetails)
            .Include(b => b.Payment)
            .AsNoTracking()
            .Where(b => b.UserId == userId)
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task<IEnumerable<Booking>> GetAllAsync() =>
        await _context.Bookings
            .Include(b => b.Items)
            .Include(b => b.GuestDetails)
            .Include(b => b.Payment)
            .AsNoTracking()
            .OrderByDescending(b => b.CreatedAt)
            .ToListAsync();

    public async Task AddAsync(Booking booking)
    {
        await _context.Bookings.AddAsync(booking);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateAsync(Booking booking)
    {
        // Use ExecuteUpdate for scalar fields to avoid graph tracking issues
        await _context.Bookings
            .Where(b => b.BookingId == booking.BookingId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(b => b.Status,    booking.Status)
                .SetProperty(b => b.UpdatedAt, booking.UpdatedAt));

        // Upsert payment if present
        if (booking.Payment != null)
        {
            var exists = await _context.Payments
                .AnyAsync(p => p.PaymentId == booking.Payment.PaymentId);

            if (!exists)
            {
                await _context.Payments.AddAsync((DomainPayment)booking.Payment);
                await _context.SaveChangesAsync();
            }
            else
            {
                await _context.Payments
                    .Where(p => p.PaymentId == booking.Payment.PaymentId)
                    .ExecuteUpdateAsync(s => s
                        .SetProperty(p => p.Status,        booking.Payment.Status)
                        .SetProperty(p => p.TransactionId, booking.Payment.TransactionId)
                        .SetProperty(p => p.ProcessedAt,   booking.Payment.ProcessedAt));
            }
        }
    }
}
