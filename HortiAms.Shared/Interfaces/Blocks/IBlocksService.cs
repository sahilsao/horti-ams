using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Blocks;

namespace HortiAms.Shared.Interfaces.Blocks
{
    public interface IBlocksService
    {
        /// <summary>Returns all blocks for a given district, ordered by name.</summary>
        Task<Result<List<BlocksDto>>> GetBlocksAsync(string districtId);
    }
}
