using HortiAms.Api.Helpers;
using HortiAms.Api.Repository.Districts;
using HortiAms.Api.Repository.Employee;
using HortiAms.Shared.Models.Employee;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Employee
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AttendanceReportController(
        IAttendanceReportRepository reportRepository,
        IDistrictsRepository districtsRepository,
        IWebHostEnvironment env) : ControllerBase
    {
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        [HttpGet]
        [Authorize(Roles = "Admin,District")]
        public async Task<IActionResult> Get([FromQuery] string? districtId, [FromQuery] int month, [FromQuery] int year)
        {
            var resolved = DistrictScopeHelper.Resolve(User, districtId, out var error);
            if (error is not null) return MapError(error.Value);

            var result = await reportRepository.GetByDistrictMonthAsync(resolved!, month, year);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpPost("upload")]
        [Authorize(Roles = "District")]
        [RequestSizeLimit(MaxFileSizeBytes)]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] int month, [FromForm] int year)
        {
            var districtId = User.Identity?.Name;
            if (string.IsNullOrEmpty(districtId)) return Unauthorized();

            if (file is null || file.Length == 0)
                return BadRequest("No file provided.");
            if (!file.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase) &&
                !file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                return BadRequest("Only PDF files are allowed.");
            if (file.Length > MaxFileSizeBytes)
                return BadRequest("File size must not exceed 5 MB.");

            // Resolve human-readable district name for the folder (matches legacy behavior)
            var districtsResult = await districtsRepository.GetDistrictsAsync();
            var districtDisplayName = districtsResult.IsSuccess
                ? districtsResult.Value!.FirstOrDefault(d => d.DistrictId.ToString() == districtId)?.DistrictName
                : null;
            var districtFolderSource = districtDisplayName ?? districtId; // fallback to raw ID if lookup fails

            var districtName = SanitizeSegment(districtFolderSource);
            var monthName = SanitizeSegment(new DateTime(year, month, 1).ToString("MMMM"));
            var relativeFolder = $"attendance-reports/{districtName}/{monthName}";
            var safeFileName = SanitizeSegment($"rptAttendence_{month:D2}_{year}") + ".pdf";

            var uploadsRoot = Path.Combine(env.WebRootPath, "uploads", "attendance-reports", districtName, monthName);
            Directory.CreateDirectory(uploadsRoot);
            var fullPath = Path.Combine(uploadsRoot, safeFileName);

            await using (var stream = new FileStream(fullPath, FileMode.Create))
                await file.CopyToAsync(stream);

            var relativePath = $"/uploads/{relativeFolder}/{safeFileName}";

            var report = new AttendanceReportModel
            {
                DistrictId = districtId,
                AttendanceMonth = month,
                AttendanceYear = year,
                FilePath = relativePath,
                FileName = file.FileName,
                UploadedBy = districtId
            };

            var dbResult = await reportRepository.SaveAsync(report);
            return dbResult.IsSuccess ? Ok(new { reportId = dbResult.Value, filePath = relativePath }) : Problem(detail: dbResult.Error, statusCode: 500);
        }

        private static string SanitizeSegment(string segment)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var cleaned = new string([.. segment.Where(c => !invalid.Contains(c))]);
            return string.IsNullOrWhiteSpace(cleaned) ? "_" : cleaned.Trim();
        }

        private IActionResult MapError(IActionResultLike error) => error switch
        {
            IActionResultLike.Unauthorized => Unauthorized(),
            IActionResultLike.BadRequest => BadRequest("districtId is required for Admin requests."),
            _ => Forbid()
        };
    }
}
