using ClosedXML.Excel;
using HortiAms.Api.Services.Dashboard;
using HortiAms.Shared.Interfaces.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Drawing;
using System.Security.Claims;

namespace HortiAms.Api.Controllers.Dashboard
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,District")]
    public class DashboardController : ControllerBase
    {
        private readonly IAttendanceSummaryService _summaryService;
        public DashboardController(IAttendanceSummaryService summaryService) => _summaryService = summaryService;

        [HttpGet("summary")]
        public async Task<IActionResult> GetSummary([FromQuery] string? districtId, [FromQuery] int month, [FromQuery] int year)
        {
            var effectiveDistrictId = ResolveDistrictId(districtId, out var error);
            if (error is not null) return error;

            var result = await _summaryService.GetEmployeeWiseSummaryAsync(effectiveDistrictId!, month, year);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpGet("summary/all")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllDistrictsSummary([FromQuery] int month, [FromQuery] int year)
        {
            var result = await _summaryService.GetEmployeeWiseSummaryForAllDistrictsAsync(month, year);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);
            return Ok(result.Value);
        }

        [HttpGet("summary/export")]
        public async Task<IActionResult> ExportSummary(
            [FromQuery] string? districtId, [FromQuery] int month, [FromQuery] int year,
            [FromQuery] bool isHindi = false, [FromQuery] string districtLabel = "")
        {
            var effectiveDistrictId = ResolveDistrictId(districtId, out var error);
            if (error is not null) return error;

            var result = await _summaryService.GetEmployeeWiseSummaryAsync(effectiveDistrictId!, month, year);
            if (!result.IsSuccess)
                return Problem(detail: result.Error, statusCode: 500);

            var monthLabel = new DateTime(year, month, 1).ToString("MMMM yyyy");

            using var workbook = new XLWorkbook();
            var wsName = isHindi ? $"उपस्थिति सारांश {monthLabel}" : $"Attendance Summary {monthLabel}";
            var ws = workbook.Worksheets.Add(wsName.Length > 31 ? wsName[..31] : wsName);

            string[] headers = isHindi
                ? new[] { "क्र.", "अधिकारी/कर्मचारी का नाम", "कर्मचारी कोड", "पदनाम", "माह में कुल दिवस",
                          "माह में कुल उपस्थित दिवस", "माह में कुल अनुपस्थित दिवस", "माह में लिए गये आकस्मिक अवकाश",
                          "अब तक लिए गये आकस्मिक अवकाश", "आकस्मिक अवकाश शेष", "माह में लिए गये ऐच्छिक अवकाश",
                          "ऐच्छिक अवकाश शेष", "कुल वेतन देय दिवस" }
                : new[] { "S.No", "Officer/Employee", "Employee Code", "Post", "Total Days In This Month",
                          "Present Days In This Month", "Absent Days In This Month", "Casual Leave Days In This Month",
                          "Total Casual Leave Taken Till Date", "Casual Leave Remaining", "Optional Leave In This Month",
                          "Optional Leave Remaining", "Total Paid Days" };

            for (int i = 0; i < headers.Length; i++)
            {
                var cell = ws.Cell(1, i + 1);
                cell.Value = headers[i];
                cell.Style.Font.Bold = true;
                cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                cell.Style.Alignment.WrapText = true;
            }

            int row = 2;
            foreach (var s in result.Value!)
            {
                ws.Cell(row, 1).Value = row - 1;
                ws.Cell(row, 2).Value = s.EmployeeName;
                ws.Cell(row, 3).Value = s.EmployeeCode;
                ws.Cell(row, 4).Value = isHindi ? s.PostNameHin : s.PostNameEng;
                ws.Cell(row, 5).Value = s.TotalDaysInMonth;
                ws.Cell(row, 6).Value = s.PresentDays;
                ws.Cell(row, 7).Value = s.AbsentDays;
                ws.Cell(row, 8).Value = s.CasualLeaveThisMonth;
                ws.Cell(row, 9).Value = s.CasualLeaveTakenTotal;

                var clRemaining = ws.Cell(row, 10);
                clRemaining.Value = s.CasualLeaveRemaining;
                clRemaining.Style.Font.FontColor = s.CasualLeaveRemaining <= 3 ? XLColor.Red : XLColor.Green;

                ws.Cell(row, 11).Value = s.OptionalLeaveThisMonth;

                var olRemaining = ws.Cell(row, 12);
                olRemaining.Value = s.OptionalLeaveRemaining;
                olRemaining.Style.Font.FontColor = s.OptionalLeaveRemaining == 0 ? XLColor.Red : XLColor.Green;

                ws.Cell(row, 13).Value = s.PaidDays;

                for (int c = 1; c <= 13; c++)
                    ws.Cell(row, c).Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;

                row++;
            }

            ws.SheetView.FreezeRows(1);
            ws.RangeUsed()?.SetAutoFilter();
            ws.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            stream.Position = 0;

            var fileName = $"AttendanceSummary_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx";
            return File(stream.ToArray(),
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                fileName);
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