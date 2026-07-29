using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Auth;
using HortiAms.Shared.Enums.Auth;

namespace HortiAms.Api.Services.Auth
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(string username, string password);
        Task<Result<LoginResponseDto>> RefreshTokenAsync(string refreshToken);
        Task<Result<PasswordUpdateResult>> ChangePasswordAsync(string currentPassword, string newPassword);
        Task<Result<PasswordUpdateResult>> AdminResetPasswordAsync(string userId, string newPassword);
        Task<Result<List<AccountDto>>> GetDistrictAccountsAsync();
        Task LogoutAsync(string? refreshToken = null);
    }

    internal class AuthService(
        ILoginService loginService,
        IPasswordService passwordService,
        IJwtTokenService jwtTokenService,
        IRefreshTokenService refreshTokenService,
        IHttpContextAccessor httpContextAccessor) : IAuthService
    {
        private string? GetClientIp() =>
            httpContextAccessor.HttpContext?.Request.Headers["X-Forwarded-For"]
                .ToString().Split(',', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim()
            ?? httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

        public async Task<Result<LoginResponseDto>> LoginAsync(string username, string password)
        {
            var user = await loginService.VerifyAsync(username, password);
            if (user is null)
                return Result<LoginResponseDto>.Failure("Invalid User ID or Password.");

            var ip = GetClientIp();

            var (accessToken, accessExpires) = jwtTokenService.GenerateToken(user, ip);
            var (refreshToken, refreshExpires) = jwtTokenService.GenerateRefreshToken();

            await refreshTokenService.StoreAsync(user.UserId, refreshToken, refreshExpires, ip);

            return Result<LoginResponseDto>.Success(new LoginResponseDto(
                accessToken, accessExpires,
                refreshToken, refreshExpires,
                user.UserId,
                System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(user.Role.ToLower()),
                user.UsernameEn, user.UsernameHi));
        }

        public async Task<Result<LoginResponseDto>> RefreshTokenAsync(string refreshToken)
        {
            var existing = await refreshTokenService.ValidateAsync(refreshToken);
            if (existing is null)
                return Result<LoginResponseDto>.Failure("Invalid or expired refresh token.");

            var user = await loginService.GetByIdAsync(existing.UserId);
            if (user is null)
                return Result<LoginResponseDto>.Failure("User not found.");

            var ip = GetClientIp();

            var (accessToken, accessExpires) = jwtTokenService.GenerateToken(user, ip);
            var (newRefreshToken, refreshExpires) = jwtTokenService.GenerateRefreshToken();

            var newRecord = await refreshTokenService.StoreAsync(user.UserId, newRefreshToken, refreshExpires, ip);
            await refreshTokenService.RevokeAsync(existing, replacedByHash: newRecord.TokenHash);

            return Result<LoginResponseDto>.Success(new LoginResponseDto(
                accessToken, accessExpires,
                newRefreshToken, refreshExpires,
                user.UserId,
                System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(user.Role.ToLower()),
                user.UsernameEn, user.UsernameHi));
        }

        public async Task<Result<PasswordUpdateResult>> ChangePasswordAsync(string currentPassword, string newPassword)
        {
            var userId = httpContextAccessor.HttpContext?.User.Identity?.Name;
            if (string.IsNullOrEmpty(userId))
                return Result<PasswordUpdateResult>.Failure("Not authenticated.");

            var result = await passwordService.UpdatePasswordAsync(userId, currentPassword, newPassword);
            return Result<PasswordUpdateResult>.Success(result);
        }

        public async Task<Result<PasswordUpdateResult>> AdminResetPasswordAsync(string userId, string newPassword)
        {
            var result = await passwordService.AdminResetPasswordAsync(userId, newPassword);
            return Result<PasswordUpdateResult>.Success(result);
        }

        public async Task<Result<List<AccountDto>>> GetDistrictAccountsAsync()
        {
            var result = await passwordService.GetDistrictAccountsAsync();
            return Result<List<AccountDto>>.Success(result);
        }

        public async Task LogoutAsync(string? refreshToken = null)
        {
            if (string.IsNullOrEmpty(refreshToken)) return;

            var existing = await refreshTokenService.ValidateAsync(refreshToken);
            if (existing is not null)
                await refreshTokenService.RevokeAsync(existing);
        }
    }
}