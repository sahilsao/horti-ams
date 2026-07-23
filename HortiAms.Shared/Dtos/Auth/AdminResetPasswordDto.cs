using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Dtos.Auth
{
    public record AdminResetPasswordDto(string UserId, string NewPassword);
}
