using IdentityService.Application.DTOs.Auth;
using IdentityService.Application.Interfaces;
using IdentityService.Domain.Entities;

namespace IdentityService.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepo;
    private readonly IRefreshTokenRepository _refreshTokenRepo;
    private readonly IOtpRepository _otpRepo;
    private readonly IJwtTokenGenerator _jwtGenerator;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IEmailService _emailService;

    public AuthService(
        IUserRepository userRepo,
        IRefreshTokenRepository refreshTokenRepo,
        IOtpRepository otpRepo,
        IJwtTokenGenerator jwtGenerator,
        IPasswordHasher passwordHasher,
        IEmailService emailService)
    {
        _userRepo = userRepo;
        _refreshTokenRepo = refreshTokenRepo;
        _otpRepo = otpRepo;
        _jwtGenerator = jwtGenerator;
        _passwordHasher = passwordHasher;
        _emailService = emailService;
    }

    public async Task<AuthResponseDto> SignupAsync(SignupRequestDto dto)
    {
        var existing = await _userRepo.GetByEmailAsync(dto.Email);
        if (existing != null)
            throw new InvalidOperationException("Email is already registered.");

        var role = dto.Role == "Admin" ? "Admin" : "Guest";

        var user = new User
        {
            FirstName       = dto.FirstName,
            LastName        = dto.LastName,
            Email           = dto.Email.ToLower().Trim(),
            PasswordHash    = _passwordHasher.Hash(dto.Password),
            PhoneNumber     = dto.PhoneNumber,
            Role            = role,
            Status          = "Active",
            IsEmailVerified = false,
            CreatedAt       = DateTime.UtcNow
        };

        await _userRepo.AddAsync(user);

        // Generate and send OTP
        await SendOtpAsync(user);

        // Return tokens but user must verify email before accessing protected routes
        return await BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto> LoginAsync(LoginRequestDto dto)
    {
        var user = await _userRepo.GetByEmailAsync(dto.Email.ToLower().Trim())
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (user.Status == "Inactive")
            throw new UnauthorizedAccessException("Account is inactive. Contact support.");

        if (!_passwordHasher.Verify(dto.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!user.IsEmailVerified)
            throw new UnauthorizedAccessException("Email not verified. Please check your inbox for the OTP.");

        return await BuildAuthResponse(user);
    }

    public async Task<AuthResponseDto> RefreshTokenAsync(RefreshTokenRequestDto dto)
    {
        var storedToken = await _refreshTokenRepo.GetByTokenAsync(dto.RefreshToken)
            ?? throw new UnauthorizedAccessException("Invalid refresh token.");

        if (storedToken.IsRevoked)
            throw new UnauthorizedAccessException("Refresh token has been revoked.");

        if (storedToken.ExpiryDate < DateTime.UtcNow)
            throw new UnauthorizedAccessException("Refresh token has expired.");

        var user = await _userRepo.GetByIdAsync(storedToken.UserId)
            ?? throw new UnauthorizedAccessException("User not found.");

        storedToken.IsRevoked = true;
        await _refreshTokenRepo.UpdateAsync(storedToken);

        return await BuildAuthResponse(user);
    }

    public async Task LogoutAsync(LogoutRequestDto dto)
    {
        var storedToken = await _refreshTokenRepo.GetByTokenAsync(dto.RefreshToken);
        if (storedToken != null)
        {
            storedToken.IsRevoked = true;
            await _refreshTokenRepo.UpdateAsync(storedToken);
        }
    }

    public async Task<string> VerifyOtpAsync(VerifyOtpDto dto)
    {
        var user = await _userRepo.GetByEmailAsync(dto.Email.ToLower().Trim())
            ?? throw new KeyNotFoundException("User not found.");

        if (user.IsEmailVerified)
            return "Email is already verified.";

        var otp = await _otpRepo.GetLatestByEmailAsync(dto.Email.ToLower().Trim())
            ?? throw new InvalidOperationException("No OTP found. Please request a new one.");

        if (otp.IsUsed)
            throw new InvalidOperationException("OTP already used. Please request a new one.");

        if (otp.ExpiresAt < DateTime.UtcNow)
            throw new InvalidOperationException("OTP has expired. Please request a new one.");

        if (otp.OtpCode != dto.OtpCode.Trim())
            throw new InvalidOperationException("Invalid OTP code.");

        // Mark OTP used and verify user
        await _otpRepo.MarkUsedAsync(otp.OtpId);
        user.IsEmailVerified = true;
        await _userRepo.UpdateAsync(user);

        return "Email verified successfully. You can now log in.";
    }

    public async Task ResendOtpAsync(ResendOtpDto dto)
    {
        var user = await _userRepo.GetByEmailAsync(dto.Email.ToLower().Trim())
            ?? throw new KeyNotFoundException("User not found.");

        if (user.IsEmailVerified)
            throw new InvalidOperationException("Email is already verified.");

        // Invalidate all previous OTPs for this email
        await _otpRepo.InvalidateAllForEmailAsync(dto.Email.ToLower().Trim());

        await SendOtpAsync(user);
    }

    // ── Helpers ──────────────────────────────────────────────────────────────

    private async Task SendOtpAsync(User user)
    {
        var otpCode = GenerateOtp();

        var otp = new OtpVerification
        {
            UserId    = user.UserId,
            Email     = user.Email,
            OtpCode   = otpCode,
            ExpiresAt = DateTime.UtcNow.AddMinutes(10), // 10 min expiry
            IsUsed    = false
        };

        await _otpRepo.AddAsync(otp);
        await _emailService.SendOtpEmailAsync(user.Email, $"{user.FirstName} {user.LastName}", otpCode);
    }

    private static string GenerateOtp()
    {
        var random = new Random();
        return random.Next(100000, 999999).ToString(); // 6-digit OTP
    }

    private async Task<AuthResponseDto> BuildAuthResponse(User user)
    {
        var accessToken = _jwtGenerator.GenerateAccessToken(user);
        var refreshTokenValue = _jwtGenerator.GenerateRefreshToken();
        var expiry = DateTime.UtcNow.AddMinutes(60);

        var refreshToken = new RefreshToken
        {
            UserId     = user.UserId,
            Token      = refreshTokenValue,
            ExpiryDate = DateTime.UtcNow.AddDays(7),
            IsRevoked  = false
        };

        await _refreshTokenRepo.AddAsync(refreshToken);

        return new AuthResponseDto
        {
            AccessToken  = accessToken,
            RefreshToken = refreshTokenValue,
            Email        = user.Email,
            Role         = user.Role,
            ExpiresAt    = expiry
        };
    }
}
