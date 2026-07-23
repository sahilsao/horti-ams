using Dapper;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Blocks;
using HortiAms.Shared.Interfaces.Blocks;

namespace HortiAms.Api.Services.Blocks
{
    public class BlocksService : IBlocksService
    {
        private readonly DapperContext _db;
        public BlocksService(DapperContext db)
        {
            _db = db;
        }

        public async Task<Result<List<BlocksDto>>> GetBlocksAsync(string districtId)
        {
            try
            {
                using var connection = _db.CreateConnection_HorticultureAMSConn();

                const string sql = """
                SELECT
                    BlockCode,
                    BlockNameEng,
                    BlockNameHin
                FROM mas_block
                WHERE district_id = @DistrictId
                ORDER BY BlockNameEng
                """;

                var result = await connection.QueryAsync<BlocksDto>(sql, new { DistrictId = districtId });
                return Result<List<BlocksDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<BlocksDto>>.Failure($"Failed to fetch blocks: {ex.Message}");
            }
        }
    }
}
