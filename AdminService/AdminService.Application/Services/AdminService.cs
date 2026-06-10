using AdminService.Application.DTOs;
using AdminService.Application.Interfaces;
using AutoMapper;

namespace AdminService.Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _repo;
    private readonly IMapper _mapper;

    public AdminService(IAdminRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<AdminUserDto>> GetAllUsersAsync()
    {
        var users = await _repo.GetAllUsersAsync();
        return _mapper.Map<IEnumerable<AdminUserDto>>(users);
    }

    public async Task<AdminUserDto> UpdateUserStatusAsync(Guid userId, UpdateUserStatusDto dto)
    {
        var user = await _repo.GetUserByIdAsync(userId)
            ?? throw new KeyNotFoundException($"User {userId} not found.");

        if (dto.Status != "Active" && dto.Status != "Inactive")
            throw new ArgumentException("Status must be 'Active' or 'Inactive'.");

        await _repo.UpdateUserStatusAsync(userId, dto.Status);
        user.Status = dto.Status;
        return _mapper.Map<AdminUserDto>(user);
    }

    public async Task<IEnumerable<AdminBookingDto>> GetAllBookingsAsync()
    {
        var bookings = await _repo.GetAllBookingsAsync();
        return _mapper.Map<IEnumerable<AdminBookingDto>>(bookings);
    }

    public async Task<AdminBookingDto> UpdateBookingStatusAsync(Guid bookingId, UpdateBookingStatusDto dto)
    {
        var booking = await _repo.GetBookingByIdAsync(bookingId)
            ?? throw new KeyNotFoundException($"Booking {bookingId} not found.");

        await _repo.UpdateBookingStatusAsync(bookingId, dto.Status);
        booking.Status = dto.Status;
        return _mapper.Map<AdminBookingDto>(booking);
    }

    public async Task<RevenueReportDto> GetRevenueReportAsync()
    {
        var bookings = (await _repo.GetAllBookingsAsync()).ToList();
        var confirmed = bookings.Where(b => b.Status == "Confirmed").ToList();

        var report = new RevenueReportDto
        {
            TotalBookings      = bookings.Count,
            ConfirmedBookings  = confirmed.Count,
            CancelledBookings  = bookings.Count(b => b.Status == "Cancelled"),
            PendingBookings    = bookings.Count(b => b.Status == "Pending"),
            TotalRevenue       = confirmed.Sum(b => b.TotalAmount),
            RevenueByMonth     = confirmed
                .GroupBy(b => b.CreatedAt.ToString("yyyy-MM"))
                .ToDictionary(g => g.Key, g => g.Sum(b => b.TotalAmount))
        };

        return report;
    }
}
