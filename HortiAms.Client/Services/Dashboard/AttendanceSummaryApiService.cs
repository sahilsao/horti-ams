using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Attendance;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Dashboard
{
    public class AttendanceSummaryApiService(HttpClient http)
    {
        public async Task<Result<List<AttendanceModel>>> GetEmployeeWiseSummaryAsync(string districtId, int month, int year)
        {
            try
            {
                var url = $"api/dashboard/summary?districtId={Uri.EscapeDataString(districtId)}&month={month}&year={year}";
                var data = await http.GetFromJsonAsync<List<AttendanceModel>>(url);
                return Result<List<AttendanceModel>>.Success(data ?? []);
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
                var data = await http.GetFromJsonAsync<Dictionary<string, List<AttendanceModel>>>(
                    $"api/dashboard/summary/all?month={month}&year={year}");
                return Result<Dictionary<string, List<AttendanceModel>>>.Success(data ?? []);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, List<AttendanceModel>>>.Failure($"Failed to fetch summaries: {ex.Message}");
            }
        }
    }
}
