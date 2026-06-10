using AdminService.Domain.Entities;

namespace AdminService.Application.Interfaces;

public interface IAdminRepository
{
    Task<IEnumerable<AdminUser>> GetAllUsersAsync();
    Task<AdminUser?> GetUserByIdAsync(Guid userId);
    Task UpsertUserAsync(AdminUser user);
    Task UpdateUserStatusAsync(Guid userId, string status);

    Task<IEnumerable<AdminBooking>> GetAllBookingsAsync();
    Task<AdminBooking?> GetBookingByIdAsync(Guid bookingId);
    Task UpsertBookingAsync(AdminBooking booking);
    Task UpdateBookingStatusAsync(Guid bookingId, string status);
}
