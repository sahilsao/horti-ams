using System.Net.Http.Headers;

namespace HortiAms.Client.Services.Auth
{
    public class AuthorizationMessageHandler : DelegatingHandler
    {
        private readonly TokenAuthenticationStateProvider _authStateProvider;
        public AuthorizationMessageHandler(TokenAuthenticationStateProvider authStateProvider)
            => _authStateProvider = authStateProvider;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await _authStateProvider.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
