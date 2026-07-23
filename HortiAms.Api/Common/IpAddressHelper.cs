namespace HortiAms.Api.Common
{
    public static class IpAddressHelper
    {
        public static string GetClientIp(HttpContext? ctx)
        {
            var fwd = ctx?.Request.Headers["X-Forwarded-For"]
                .ToString().Split(',', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault()?.Trim();
            return fwd ?? ctx?.Connection.RemoteIpAddress?.ToString() ?? "Unknown";
        }
    }
}
