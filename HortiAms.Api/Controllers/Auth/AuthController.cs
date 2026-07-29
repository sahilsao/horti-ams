using HortiAms.Api.Services.Auth;
using HortiAms.Shared.Dtos.Auth;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Auth
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController(IAuthService authService) : ControllerBase
    {
        [HttpPost("login")]
        [AllowAnonymous]
        public async Task<IActionResult> Login(LoginRequestDto request)
        {
            var result = await authService.LoginAsync(request.Username, request.Password);
            return result.IsSuccess ? Ok(result.Value) : Unauthorized(result.Error);
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword(ChangePasswordDto request)
        {
            var result = await authService.ChangePasswordAsync(request.CurrentPassword, request.NewPassword);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpPost("admin-reset-password")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> AdminResetPassword(AdminResetPasswordDto request)
        {
            var result = await authService.AdminResetPasswordAsync(request.UserId, request.NewPassword);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpGet("district-accounts")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDistrictAccounts()
        {
            var result = await authService.GetDistrictAccountsAsync();
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] RefreshTokenRequestDto dto)
        {
            var result = await authService.RefreshTokenAsync(dto.RefreshToken);
            return result.IsSuccess ? Ok(result.Value) : Unauthorized(result.Error);
        }

        [HttpPost("logout")]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequestDto? dto)
        {
            await authService.LogoutAsync(dto?.RefreshToken);
            return Ok();
        }
    }
}
