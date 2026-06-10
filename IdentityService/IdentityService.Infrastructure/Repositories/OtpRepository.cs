using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;
using IdentityService.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace IdentityService.Infrastructure.Repositories;

public class OtpRepository : IOtpRepository
{
    private readonly AppDbContext _context;
    public OtpRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(OtpVerification otp)
    {
        await _context.OtpVerifications.AddAsync(otp);
        await _context.SaveChangesAsync();
    }

    public async Task<OtpVerification?> GetLatestByEmailAsync(string email) =>
        await _context.OtpVerifications
            .Where(o => o.Email == email && !o.IsUsed)
            .OrderByDescending(o => o.CreatedAt)
            .FirstOrDefaultAsync();

    public async Task MarkUsedAsync(Guid otpId)
    {
        var otp = await _context.OtpVerifications.FindAsync(otpId);
        if (otp != null)
        {
            otp.IsUsed = true;
            await _context.SaveChangesAsync();
        }
    }

    public async Task InvalidateAllForEmailAsync(string email)
    {
        var otps = await _context.OtpVerifications
            .Where(o => o.Email == email && !o.IsUsed)
            .ToListAsync();
        otps.ForEach(o => o.IsUsed = true);
        await _context.SaveChangesAsync();
    }
}
