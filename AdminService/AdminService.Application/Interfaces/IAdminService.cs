using AdminService.Application.DTOs;

namespace AdminService.Application.Interfaces;

public interface IAdminService
{
    Task<IEnumerable<AdminUserDto>> GetAllUsersAsync();
    Task<AdminUserDto> UpdateUserStatusAsync(Guid userId, UpdateUserStatusDto dto);
    Task<IEnumerable<AdminBookingDto>> GetAllBookingsAsync();
    Task<AdminBookingDto> UpdateBookingStatusAsync(Guid bookingId, UpdateBookingStatusDto dto);
    Task<RevenueReportDto> GetRevenueReportAsync();
}
