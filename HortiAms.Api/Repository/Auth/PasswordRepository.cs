using Dapper;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Dtos.Auth;
using HortiAms.Shared.Enums.Auth;

namespace HortiAms.Api.Repository.Auth
{
    internal interface IPasswordRepository
    {
        Task<PasswordUpdateResult> UpdatePasswordAsync(string userId, string currentPassword, string newPassword);
        Task<PasswordUpdateResult> AdminResetPasswordAsync(string userId, string newPassword);
        Task<List<AccountDto>> GetDistrictAccountsAsync();
    }

    public class PasswordRepository(DapperContext db) : IPasswordRepository
    {
        public async Task<PasswordUpdateResult> UpdatePasswordAsync(string userId, string currentPassword, string newPassword)
        {
            const string fetchSql = "SELECT password FROM mas_attendance_accounts WHERE userid = @UserId";
            const string updateSql = "UPDATE mas_attendance_accounts SET password = @NewPassword WHERE userid = @UserId";

            using var connection = db.CreateConnection_HorticultureAMSConn();
            var storedHash = await connection.QuerySingleOrDefaultAsync<string>(fetchSql, new { UserId = userId });
            if (storedHash is null) return PasswordUpdateResult.UserNotFound;

            if (!BCrypt.Net.BCrypt.Verify(currentPassword, storedHash))
                return PasswordUpdateResult.WrongCurrentPassword;

            var newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await connection.ExecuteAsync(updateSql, new { NewPassword = newHash, UserId = userId });
            return PasswordUpdateResult.Success;
        }

        public async Task<PasswordUpdateResult> AdminResetPasswordAsync(string userId, string newPassword)
        {
            const string existsSql = "SELECT userid FROM mas_attendance_accounts WHERE userid = @UserId";
            const string updateSql = "UPDATE mas_attendance_accounts SET password = @NewPassword WHERE userid = @UserId";

            using var connection = db.CreateConnection_HorticultureAMSConn();
            var exists = await connection.QuerySingleOrDefaultAsync<string>(existsSql, new { UserId = userId });
            if (exists is null) return PasswordUpdateResult.UserNotFound;

            var newHash = BCrypt.Net.BCrypt.HashPassword(newPassword);
            await connection.ExecuteAsync(updateSql, new { NewPassword = newHash, UserId = userId });
            return PasswordUpdateResult.Success;
        }

        public async Task<List<AccountDto>> GetDistrictAccountsAsync()
        {
            const string sql = """
            SELECT userid AS UserId, role AS Role
            FROM mas_attendance_accounts
            WHERE userid <> 'admin'
            ORDER BY userid DESC
            """;
            using var connection = db.CreateConnection_HorticultureAMSConn();
            var result = await connection.QueryAsync<AccountDto>(sql);
            return result.ToList();
        }
    }
}

