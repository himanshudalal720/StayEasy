using IdentityService.Application.DTOs.User;
using IdentityService.Application.DTOs.Admin;

namespace IdentityService.Application.Interfaces;

public interface IUserService
{
    Task<UserProfileDto> GetProfileAsync(Guid userId);
    Task<UserProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto);
    Task<IEnumerable<UserProfileDto>> GetAllUsersAsync();
    Task<UserProfileDto> UpdateUserStatusAsync(Guid userId, UpdateUserStatusDto dto);
}
