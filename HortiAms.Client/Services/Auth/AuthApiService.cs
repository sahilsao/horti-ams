using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Auth;
using HortiAms.Shared.Interfaces.Auth;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Components.Authorization;
using HortiAms.Shared.Enums.Auth;


namespace HortiAms.Client.Services.Auth
{
    public class AuthApiService : IAuthService
    {
        private readonly HttpClient _http;
        private readonly TokenAuthenticationStateProvider _authStateProvider;

        public AuthApiService(HttpClient http, AuthenticationStateProvider authStateProvider)
        {
            _http = http;
            _authStateProvider = (TokenAuthenticationStateProvider)authStateProvider;
        }

        public async Task<Result<LoginResponseDto>> LoginAsync(string username, string password)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/auth/login", new LoginRequestDto(username, password));
                if (!response.IsSuccessStatusCode)
                {
                    var error = await response.Content.ReadAsStringAsync();
                    return Result<LoginResponseDto>.Failure(string.IsNullOrWhiteSpace(error) ? "Invalid User ID or Password." : error);
                }

                var data = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
                if (data is null) return Result<LoginResponseDto>.Failure("Empty response from server.");

                await _authStateProvider.MarkUserAsAuthenticated(data.Token);
                return Result<LoginResponseDto>.Success(data);
            }
            catch (Exception ex)
            {
                return Result<LoginResponseDto>.Failure($"Login failed: {ex.Message}");
            }
        }

        public async Task<Result<PasswordUpdateResult>> ChangePasswordAsync(string currentPassword, string newPassword)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/auth/change-password", new ChangePasswordDto(currentPassword, newPassword));
                if (!response.IsSuccessStatusCode)
                    return Result<PasswordUpdateResult>.Failure(await response.Content.ReadAsStringAsync());

                var result = await response.Content.ReadFromJsonAsync<PasswordUpdateResult>();
                return Result<PasswordUpdateResult>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PasswordUpdateResult>.Failure($"Failed to update password: {ex.Message}");
            }
        }

        public async Task<Result<PasswordUpdateResult>> AdminResetPasswordAsync(string userId, string newPassword)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/auth/admin-reset-password", new AdminResetPasswordDto(userId, newPassword));
                if (!response.IsSuccessStatusCode)
                    return Result<PasswordUpdateResult>.Failure(await response.Content.ReadAsStringAsync());

                var result = await response.Content.ReadFromJsonAsync<PasswordUpdateResult>();
                return Result<PasswordUpdateResult>.Success(result);
            }
            catch (Exception ex)
            {
                return Result<PasswordUpdateResult>.Failure($"Failed to reset password: {ex.Message}");
            }
        }

        public async Task<Result<List<AccountDto>>> GetDistrictAccountsAsync()
        {
            try
            {
                var data = await _http.GetFromJsonAsync<List<AccountDto>>("api/auth/district-accounts");
                return Result<List<AccountDto>>.Success(data ?? new List<AccountDto>());
            }
            catch (Exception ex)
            {
                return Result<List<AccountDto>>.Failure($"Failed to load accounts: {ex.Message}");
            }
        }

        public async Task LogoutAsync() => await _authStateProvider.MarkUserAsLoggedOut();
    }
}
