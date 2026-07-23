namespace HortiAms.Client.Services.Auth
{
    public interface IUserContextService
    {
        Task<CurrentUserInfo> GetCurrentUserAsync();
    }

    public record CurrentUserInfo(string UserId, string UsernameEn, string UsernameHi);
}
