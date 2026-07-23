using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Auth;
using HortiAms.Shared.Enums.Auth;

namespace HortiAms.Shared.Interfaces.Auth
{
    public interface IAuthService
    {
        Task<Result<LoginResponseDto>> LoginAsync(string username, string password);
        Task<Result<PasswordUpdateResult>> ChangePasswordAsync(string currentPassword, string newPassword);
        Task<Result<PasswordUpdateResult>> AdminResetPasswordAsync(string userId, string newPassword);
        Task<Result<List<AccountDto>>> GetDistrictAccountsAsync();
        Task LogoutAsync();
    }
}
