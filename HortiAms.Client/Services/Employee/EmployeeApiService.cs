using HortiAms.Shared.Common;
using HortiAms.Shared.Interfaces.Employee;
using HortiAms.Shared.Models.Employee;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Employee
{
    public class EmployeeApiService : IEmployeeService
    {
        private readonly HttpClient _http;
        public EmployeeApiService(HttpClient http) => _http = http;

        public async Task<Result<int>> SaveAsync(EmployeeModel model)
        {
            try
            {
                var response = await _http.PostAsJsonAsync("api/employee", model);
                if (!response.IsSuccessStatusCode)
                    return Result<int>.Failure(await response.Content.ReadAsStringAsync());
                var rows = await response.Content.ReadFromJsonAsync<int>();
                return Result<int>.Success(rows);
            }
            catch (Exception ex) { return Result<int>.Failure($"Failed to save employee: {ex.Message}"); }
        }

        public async Task<Result<List<EmployeeModel>>> GetAllAsync()
        {
            try
            {
                var data = await _http.GetFromJsonAsync<List<EmployeeModel>>("api/employee");
                return Result<List<EmployeeModel>>.Success(data ?? new List<EmployeeModel>());
            }
            catch (Exception ex) { return Result<List<EmployeeModel>>.Failure($"Failed to fetch employees: {ex.Message}"); }
        }

        public async Task<Result<EmployeeModel>> GetByIdAsync(long employeeId)
        {
            try
            {
                var data = await _http.GetFromJsonAsync<EmployeeModel>($"api/employee/{employeeId}");
                return data is not null ? Result<EmployeeModel>.Success(data) : Result<EmployeeModel>.Failure("Not found.");
            }
            catch (Exception ex) { return Result<EmployeeModel>.Failure($"Failed to fetch employee: {ex.Message}"); }
        }

        public async Task<Result<List<EmployeeModel>>> GetByDistrictIdAsync(string districtId)
        {
            try
            {
                var url = $"api/employee/district?districtId={Uri.EscapeDataString(districtId)}";
                var data = await _http.GetFromJsonAsync<List<EmployeeModel>>(url);
                return Result<List<EmployeeModel>>.Success(data ?? new List<EmployeeModel>());
            }
            catch (Exception ex) { return Result<List<EmployeeModel>>.Failure($"Failed to fetch employees by district: {ex.Message}"); }
        }

        public async Task<Result<int>> DeleteAsync(long employeeId)
        {
            try
            {
                var response = await _http.DeleteAsync($"api/employee/{employeeId}");
                if (!response.IsSuccessStatusCode)
                    return Result<int>.Failure(await response.Content.ReadAsStringAsync());
                var rows = await response.Content.ReadFromJsonAsync<int>();
                return Result<int>.Success(rows);
            }
            catch (Exception ex) { return Result<int>.Failure($"Failed to delete employee: {ex.Message}"); }
        }
    }
}
