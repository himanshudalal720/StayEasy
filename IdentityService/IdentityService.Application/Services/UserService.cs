using AutoMapper;
using IdentityService.Application.DTOs.Admin;
using IdentityService.Application.DTOs.User;
using IdentityService.Application.Interfaces;

namespace IdentityService.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepo;
    private readonly IMapper _mapper;

    public UserService(IUserRepository userRepo, IMapper mapper)
    {
        _userRepo = userRepo;
        _mapper = mapper;
    }

    public async Task<UserProfileDto> GetProfileAsync(Guid userId)
    {
        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");
        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task<UserProfileDto> UpdateProfileAsync(Guid userId, UpdateProfileDto dto)
    {
        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        user.FirstName = dto.FirstName;
        user.LastName = dto.LastName;
        user.PhoneNumber = dto.PhoneNumber;

        await _userRepo.UpdateAsync(user);
        return _mapper.Map<UserProfileDto>(user);
    }

    public async Task<IEnumerable<UserProfileDto>> GetAllUsersAsync()
    {
        var users = await _userRepo.GetAllAsync();
        return _mapper.Map<IEnumerable<UserProfileDto>>(users);
    }

    public async Task<UserProfileDto> UpdateUserStatusAsync(Guid userId, UpdateUserStatusDto dto)
    {
        var user = await _userRepo.GetByIdAsync(userId)
            ?? throw new KeyNotFoundException("User not found.");

        if (dto.Status != "Active" && dto.Status != "Inactive")
            throw new ArgumentException("Status must be 'Active' or 'Inactive'.");

        user.Status = dto.Status;
        await _userRepo.UpdateAsync(user);
        return _mapper.Map<UserProfileDto>(user);
    }
}
