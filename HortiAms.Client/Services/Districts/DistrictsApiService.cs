using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Districts;
using HortiAms.Shared.Interfaces.Districts;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Districts
{
    public class DistrictsApiService : IDistrictsService
    {
        private readonly HttpClient _http;

        public DistrictsApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Result<List<DistrictsDto>>> GetDistrictsAsync()
        {
            try
            {
                var data = await _http.GetFromJsonAsync<List<DistrictsDto>>("api/districts");
                return Result<List<DistrictsDto>>.Success(data ?? new List<DistrictsDto>());
            }
            catch (Exception ex)
            {
                return Result<List<DistrictsDto>>.Failure($"Failed to fetch districts: {ex.Message}");
            }
        }
    }
}
