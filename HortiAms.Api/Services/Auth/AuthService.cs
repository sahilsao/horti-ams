using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Auth;
using HortiAms.Shared.Enums.Auth;
using HortiAms.Shared.Interfaces.Auth;

namespace HortiAms.Api.Services.Auth
{
    internal class AuthService : IAuthService
    {
        private readonly ILoginService _loginService;
        private readonly IPasswordService _passwordService;
        private readonly IJwtTokenService _jwtTokenService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public AuthService(
            ILoginService loginService,
            IPasswordService passwordService,
            IJwtTokenService jwtTokenService,
            IHttpContextAccessor httpContextAccessor)
        {
            _loginService = loginService;
            _passwordService = passwordService;
            _jwtTokenService = jwtTokenService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(string username, string password)
        {
            var user = await _loginService.VerifyAsync(username, password);
            if (user is null)
                return Result<LoginResponseDto>.Failure("Invalid User ID or Password.");

            var ip = _httpContextAccessor.HttpContext?.Request.Headers["X-Forwarded-For"]
                        .ToString().Split(',', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim()
                     ?? _httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString();

            var (token, expires) = _jwtTokenService.GenerateToken(user, ip);

            return Result<LoginResponseDto>.Success(new LoginResponseDto(
                token, expires, user.UserId,
                System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(user.Role.ToLower()),
                user.UsernameEn, user.UsernameHi));
        }

        public async Task<Result<PasswordUpdateResult>> ChangePasswordAsync(string currentPassword, string newPassword)
        {
            var userId = _httpContextAccessor.HttpContext?.User.Identity?.Name;
            if (string.IsNullOrEmpty(userId))
                return Result<PasswordUpdateResult>.Failure("Not authenticated.");

            var result = await _passwordService.UpdatePasswordAsync(userId, currentPassword, newPassword);
            return Result<PasswordUpdateResult>.Success(result);
        }

        public async Task<Result<PasswordUpdateResult>> AdminResetPasswordAsync(string userId, string newPassword)
        {
            var result = await _passwordService.AdminResetPasswordAsync(userId, newPassword);
            return Result<PasswordUpdateResult>.Success(result);
        }

        public async Task<Result<List<AccountDto>>> GetDistrictAccountsAsync()
        {
            var result = await _passwordService.GetDistrictAccountsAsync();
            return Result<List<AccountDto>>.Success(result);
        }

        public Task LogoutAsync() => Task.CompletedTask;
    }
}