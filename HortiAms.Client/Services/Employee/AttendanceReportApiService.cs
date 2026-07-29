using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Employee;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Employee
{
    public class AttendanceReportApiService(HttpClient http)
    {
        public async Task<Result<AttendanceReportModel>> GetByDistrictMonthAsync(string districtId, int month, int year)
        {
            try
            {
                var url = $"api/attendancereport?districtId={Uri.EscapeDataString(districtId)}&month={month}&year={year}";
                var response = await http.GetAsync(url);
                if (!response.IsSuccessStatusCode)
                    return Result<AttendanceReportModel>.Failure("No report uploaded yet.");
                var data = await response.Content.ReadFromJsonAsync<AttendanceReportModel>();
                return data is not null ? Result<AttendanceReportModel>.Success(data) : Result<AttendanceReportModel>.Failure("No report uploaded yet.");
            }
            catch (Exception ex) { return Result<AttendanceReportModel>.Failure($"Lookup failed: {ex.Message}"); }
        }

        // Not used by the upload page (which posts the file directly to /upload) — kept for interface completeness.
#pragma warning disable IDE0060 // Remove unused parameter
        public static Task<Result<long>> SaveAsync(AttendanceReportModel report)
#pragma warning restore IDE0060 // Remove unused parameter
        {
            return Task.FromResult(Result<long>.Failure("Use the multipart upload endpoint instead."));
        }
    }
}
