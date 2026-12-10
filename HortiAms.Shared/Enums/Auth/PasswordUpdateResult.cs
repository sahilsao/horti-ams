using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Enums.Authentication
{
    public enum PasswordUpdateResult
    {
        Success,
        UserNotFound,
        WrongCurrentPassword
    }
}
