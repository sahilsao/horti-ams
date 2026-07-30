using Dapper;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Blocks;

namespace HortiAms.Api.Repository.Blocks
{
    public interface IBlocksRepository
    {
        /// <summary>Returns all blocks for a given district, ordered by name.</summary>
        Task<Result<List<BlocksDto>>> GetBlocksAsync(string districtId);
    }

    public class BlocksRepository(DapperContext db) : IBlocksRepository
    {
        public async Task<Result<List<BlocksDto>>> GetBlocksAsync(string districtId)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();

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
