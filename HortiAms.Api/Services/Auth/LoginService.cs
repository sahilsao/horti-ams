using Dapper;
using HortiAms.Api.Data.Contexts;

namespace HortiAms.Api.Services.Auth
{
    internal class LoginService : ILoginService
    {
        private readonly DapperContext _db;
        public LoginService(DapperContext db) => _db = db;

        public async Task<LoginRecord?> VerifyAsync(string userId, string password)
        {
            using var connection = _db.CreateConnection_HorticultureAMSConn();
            const string sql = """
            SELECT
                maa.userid AS UserId,
                maa.password AS Password,
                maa.role AS Role,
                CASE WHEN maa.userid = 'admin' THEN 'Administrator' ELSE md.district_name_en END AS UsernameEn,
                CASE WHEN maa.userid = 'admin' THEN 'एडमिन' ELSE md.district_name_hi END AS UsernameHi
            FROM mas_attendance_accounts maa
            LEFT JOIN mas_district_office md
                ON (maa.userid REGEXP '^[0-9]+$' AND CAST(maa.userid AS UNSIGNED) = md.district_id)
            WHERE maa.userid = @userid
            """;

            var record = await connection.QueryFirstOrDefaultAsync<LoginRecord>(sql, new { userid = userId });
            if (record is null) return null;

            return BCrypt.Net.BCrypt.Verify(password, record.Password) ? record : null;
        }
    }
}
