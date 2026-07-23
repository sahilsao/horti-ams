using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Blocks;
using HortiAms.Shared.Interfaces.Blocks;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Blocks
{
    public class BlocksApiService : IBlocksService
    {
        private readonly HttpClient _http;

        public BlocksApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<Result<List<BlocksDto>>> GetBlocksAsync(string districtId)
        {
            try
            {
                var data = await _http.GetFromJsonAsync<List<BlocksDto>>(
                    $"api/blocks?districtId={Uri.EscapeDataString(districtId)}");
                return Result<List<BlocksDto>>.Success(data ?? new List<BlocksDto>());
            }
            catch (Exception ex)
            {
                return Result<List<BlocksDto>>.Failure($"Failed to fetch blocks: {ex.Message}");
            }
        }
    }
}
