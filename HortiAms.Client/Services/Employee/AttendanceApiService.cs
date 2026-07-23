using HortiAms.Shared.Common;
using HortiAms.Shared.Interfaces.Employee;
using HortiAms.Shared.Models.Attendance;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Employee
{
    public class AttendanceApiService : IAttendanceService
    {
        private readonly HttpClient _http;
        public AttendanceApiService(HttpClient http) => _http = http;

        public async Task<Result<int>> SaveAsync(AttendanceModel model)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/attendance", model);
                if (!response.IsSuccessStatusCode)
                    return Result<int>.Failure(await response.Content.ReadAsStringAsync());
                var rows = await response.Content.ReadFromJsonAsync<int>();
                return Result<int>.Success(rows);
            }
            catch (Exception ex) { return Result<int>.Failure($"Failed to save attendance: {ex.Message}"); }
        }

        public async Task<Result<AttendanceModel>> GetByEmployeeMonthAsync(string employeeCode, int month, int year)
        {
            try
            {
                var response = await _http.GetAsync($"api/attendance/{employeeCode}/{month}/{year}");
                if (!response.IsSuccessStatusCode)
                    return Result<AttendanceModel>.Failure("No record found.");
                var data = await response.Content.ReadFromJsonAsync<AttendanceModel>();
                return data is not null ? Result<AttendanceModel>.Success(data) : Result<AttendanceModel>.Failure("No record found.");
            }
            catch (Exception ex) { return Result<AttendanceModel>.Failure($"Failed to fetch attendance: {ex.Message}"); }
        }

        public async Task<int> GetEmployeeCasualLeaveTotalAsync(string employeeCode)
        {
            try { return await _http.GetFromJsonAsync<int>($"api/attendance/casual-leave-total/{employeeCode}"); }
            catch { return 0; }
        }

        public async Task<int> GetEmployeeOptionalLeaveTotalAsync(string employeeCode)
        {
            try { return await _http.GetFromJsonAsync<int>($"api/attendance/optional-leave-total/{employeeCode}"); }
            catch { return 0; }
        }

        public async Task<string?> GetEmployeeDistrictIdAsync(string employeeCode)
        {
            try { return await _http.GetFromJsonAsync<string?>($"api/attendance/district-of/{employeeCode}"); }
            catch { return null; }
        }
    }
}
