using HortiAms.Api.Data.Contexts;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace HortiAms.Api.Services.Auth
{
    internal class JwtTokenService : IJwtTokenService
    {
        private readonly IConfiguration _config;
        public JwtTokenService(IConfiguration config) => _config = config;

        public (string Token, DateTime ExpiresAtUtc) GenerateToken(LoginRecord user, string? ipAddress)
        {
            var jwtSection = _config.GetSection("Jwt");
            var key = jwtSection["Key"]!;
            var issuer = jwtSection["Issuer"]!;
            var audience = jwtSection["Audience"]!;
            var expiryHours = double.Parse(jwtSection["ExpiryHours"] ?? "8");

            var role = System.Globalization.CultureInfo.CurrentCulture.TextInfo.ToTitleCase(user.Role.ToLower());
            var expires = DateTime.UtcNow.AddHours(expiryHours);

            var claims = new List<Claim>
            {
                new(ClaimTypes.Name, user.UserId),
                new(ClaimTypes.Role, role),
                new("username_en", user.UsernameEn ?? ""),
                new("username_hi", user.UsernameHi ?? ""),
            };
            if (!string.IsNullOrEmpty(ipAddress))
                claims.Add(new Claim("ip", ipAddress));

            var credentials = new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: expires,
                signingCredentials: credentials);

            return (new JwtSecurityTokenHandler().WriteToken(token), expires);
        }
    }
}
