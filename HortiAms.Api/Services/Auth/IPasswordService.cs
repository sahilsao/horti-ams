using HortiAms.Shared.Dtos.Auth;
using HortiAms.Shared.Enums.Auth;

namespace HortiAms.Api.Services.Auth
{
    internal interface IPasswordService
    {
        Task<PasswordUpdateResult> UpdatePasswordAsync(string userId, string currentPassword, string newPassword);
        Task<PasswordUpdateResult> AdminResetPasswordAsync(string userId, string newPassword);
        Task<List<AccountDto>> GetDistrictAccountsAsync();
    }
}
