using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Dtos.Auth
{
    public record LoginResponseDto(
        string Token,
        DateTime ExpiresAtUtc,
        string UserId,
        string Role,
        string UsernameEn,
        string UsernameHi
    );
}
