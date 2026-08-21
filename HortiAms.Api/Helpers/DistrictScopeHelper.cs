using System.Security.Claims;

namespace HortiAms.Api.Helpers
{
    public static class DistrictScopeHelper
    {
        /// <summary>
        /// District-role callers are forced to their own district (from the JWT identity),
        /// regardless of what districtId was requested. Admin callers must supply one explicitly.
        /// </summary>
        public static string? Resolve(ClaimsPrincipal user, string? requestedDistrictId, out IActionResultLike? error)
        {
            error = null;
            var role = user.FindFirst(ClaimTypes.Role)?.Value;
            var callerId = user.Identity?.Name;

            if (role == "District")
            {
                if (string.IsNullOrEmpty(callerId))
                {
                    error = IActionResultLike.Unauthorized;
                    return null;
                }
                return callerId;
            }

            if (role == "Admin")
            {
                if (string.IsNullOrWhiteSpace(requestedDistrictId))
                {
                    error = IActionResultLike.BadRequest;
                    return null;
                }
                return requestedDistrictId;
            }

            error = IActionResultLike.Forbidden;
            return null;
        }
    }

    public enum IActionResultLike { Unauthorized, BadRequest, Forbidden }
}
