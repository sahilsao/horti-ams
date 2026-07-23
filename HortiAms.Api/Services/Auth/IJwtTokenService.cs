using HortiAms.Api.Data.Contexts;

namespace HortiAms.Api.Services.Auth
{
    internal interface IJwtTokenService
    {
        (string Token, DateTime ExpiresAtUtc) GenerateToken(LoginRecord user, string? ipAddress);
    }
}
