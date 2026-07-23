using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Districts;

namespace HortiAms.Shared.Interfaces.Districts
{
    public interface IDistrictsService
    {
        /// <summary>Returns all districts</summary>
        Task<Result<List<DistrictsDto>>> GetDistrictsAsync();
    }
}
