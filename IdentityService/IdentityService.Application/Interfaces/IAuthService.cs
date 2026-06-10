using IdentityService.Application.DTOs.Auth;

namespace IdentityService.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponseDto> SignupAsync(SignupRequestDto dto);
    Task<AuthResponseDto> LoginAsync(LoginRequestDto dto);
    Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto);
    Task LogoutAsync(LogoutRequestDto dto);
    Task<string> VerifyOtpAsync(VerifyOtpDto dto);
    Task ResendOtpAsync(ResendOtpDto dto);
}
