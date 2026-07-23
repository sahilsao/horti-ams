using Microsoft.AspNetCore.Components.Authorization;

namespace HortiAms.Client.Services.Auth
{
    public class UserContextService : IUserContextService
    {
        private readonly AuthenticationStateProvider _authStateProvider;
        public UserContextService(AuthenticationStateProvider authStateProvider) => _authStateProvider = authStateProvider;

        public async Task<CurrentUserInfo> GetCurrentUserAsync()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            var user = authState.User;

            var userId = user.Identity?.Name ?? "";
            var usernameEn = user.FindFirst("username_en")?.Value ?? "";
            var usernameHi = user.FindFirst("username_hi")?.Value ?? "";

            return new CurrentUserInfo(userId, usernameEn, usernameHi);
        }
    }
}
