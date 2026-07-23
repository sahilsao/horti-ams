using HortiAms.Api.Data.Contexts;

namespace HortiAms.Api.Services.Auth
{
    internal interface ILoginService
    {
        Task<LoginRecord?> VerifyAsync(string userId, string password);
    }
}
