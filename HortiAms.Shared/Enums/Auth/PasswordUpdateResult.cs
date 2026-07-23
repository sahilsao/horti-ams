using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Enums.Auth
{
    public enum PasswordUpdateResult
    {
        Success,
        UserNotFound,
        WrongCurrentPassword
    }
}
