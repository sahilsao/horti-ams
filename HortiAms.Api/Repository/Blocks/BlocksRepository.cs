using Dapper;
using HortiAms.Api.Data;
using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Blocks;

namespace HortiAms.Api.Repository.Blocks
{
    public class BlocksRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<BlocksDto>>> GetBlocksAsync(string districtId)
        {
            using var connection = dbFactory.CreateConnection(HortiDb.Ams);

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
    }
}
