using HortiAms.Shared.Common;
using HortiAms.Shared.Interfaces.Dashboard;
using HortiAms.Shared.Models.Attendance;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Dashboard
{
    public class AttendanceSummaryApiService : IAttendanceSummaryService
    {
        private readonly HttpClient _http;
        public AttendanceSummaryApiService(HttpClient http) => _http = http;

        public async Task<Result<List<AttendanceModel>>> GetEmployeeWiseSummaryAsync(string districtId, int month, int year)
        {
            try
            {
                var url = $"api/dashboard/summary?districtId={Uri.EscapeDataString(districtId)}&month={month}&year={year}";
                var data = await _http.GetFromJsonAsync<List<AttendanceModel>>(url);
                return Result<List<AttendanceModel>>.Success(data ?? new List<AttendanceModel>());
            }
            catch (Exception ex)
            {
                return Result<List<AttendanceModel>>.Failure($"Failed to fetch summary: {ex.Message}");
            }
        }

        public async Task<Result<Dictionary<string, List<AttendanceModel>>>> GetEmployeeWiseSummaryForAllDistrictsAsync(int month, int year)
        {
            try
            {
                var data = await _http.GetFromJsonAsync<Dictionary<string, List<AttendanceModel>>>(
                    $"api/dashboard/summary/all?month={month}&year={year}");
                return Result<Dictionary<string, List<AttendanceModel>>>.Success(data ?? new());
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, List<AttendanceModel>>>.Failure($"Failed to fetch summaries: {ex.Message}");
            }
        }
    }
}
