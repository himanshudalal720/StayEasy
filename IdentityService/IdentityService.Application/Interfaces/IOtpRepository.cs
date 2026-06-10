using IdentityService.Domain.Entities;

namespace IdentityService.Application.Interfaces;

public interface IOtpRepository
{
    Task AddAsync(OtpVerification otp);
    Task<OtpVerification?> GetLatestByEmailAsync(string email);
    Task MarkUsedAsync(Guid otpId);
    Task InvalidateAllForEmailAsync(string email);
}
