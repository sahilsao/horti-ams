using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Blocks;
using System.Net.Http.Json;

namespace HortiAms.Client.Services.Blocks
{
    public class BlocksApiService(HttpClient http)
    {
        public async Task<Result<List<BlocksDto>>> GetBlocksAsync(string districtId)
        {
            try
            {
                var data = await http.GetFromJsonAsync<List<BlocksDto>>(
                    $"api/blocks?districtId={Uri.EscapeDataString(districtId)}");
                return Result<List<BlocksDto>>.Success(data ?? []);
            }
            catch (Exception ex)
            {
                return Result<List<BlocksDto>>.Failure($"Failed to fetch blocks: {ex.Message}");
            }
        }
    }
}
