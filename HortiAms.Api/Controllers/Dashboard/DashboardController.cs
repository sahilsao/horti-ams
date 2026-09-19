using HortiAms.Api.Repository.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Security.Claims;

namespace HortiAms.Api.Controllers.Dashboard
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,District")]
    public class DashboardController(IAttendanceSummaryRepository summaryRepository) : ControllerBase
    {
        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] string? districtId, [FromQuery] int month, [FromQuery] int year)
        {
            var effectiveDistrictId = ResolveDistrictId(districtId, out var error);
            if (error is not null) return error;

            var result = await summaryRepository.GetEmployeeWiseSummaryAsync(effectiveDistrictId!, month, year);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpGet("summary/all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllDistrictsSummary([FromQuery] int month, [FromQuery] int year)
        {
            var result = await summaryRepository.GetEmployeeWiseSummaryForAllDistrictsAsync(month, year);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result.Value);
        }       

        /// <summary>
        /// Enforces: District-role callers can only ever see their own district,
        /// regardless of what districtId was passed in the query string.
        /// Admin callers must explicitly supply a districtId.
        /// </summary>
        private string? ResolveDistrictId(string? requestedDistrictId, out IActionResult? error)
        {
            error = null;
            var role = User.FindFirst(ClaimTypes.Role)?.Value;
            var callerId = User.Identity?.Name;

            if (role == "District")
            {
                if (string.IsNullOrEmpty(callerId))
                {
                    error = Unauthorized();
                    return null;
                }
                return callerId;
            }

            if (role == "Admin")
            {
                if (string.IsNullOrWhiteSpace(requestedDistrictId))
                {
                    error = BadRequest("districtId is required for Admin requests.");
                    return null;
                }
                return requestedDistrictId;
            }

            error = Forbid();
            return null;
        }
    }
}