using Dapper;
using HortiAms.Api.Data;
using HortiAms.Shared.Common;
using HortiAms.Shared.Dtos.Districts;

namespace HortiAms.Api.Repository.Districts
{
    public interface IDistrictsRepository
    {
        /// <summary>Returns all districts</summary>
        Task<Result<List<DistrictsDto>>> GetDistrictsAsync();
    }

    public class DistrictsRepository(IDbConnectionFactory dbFactory) : IDistrictsRepository
    {
        public async Task<Result<List<DistrictsDto>>> GetDistrictsAsync()
        {
            try
            {
                using var connection = dbFactory.CreateConnection(HortiDb.Ams);
                const string sql = """
                SELECT district_id as DistrictId, district_name_en as DistrictName, district_name_hi as DistrictNameHindi
                FROM mas_district_office Where state_code = '22'
                ORDER BY
                CASE 
                    WHEN district_id = 99 THEN 0 
                    WHEN district_id = 98 THEN 1 
                    ELSE 2 
                END,
                DistrictName
                """;
                var result = await connection.QueryAsync<DistrictsDto>(sql);
                return Result<List<DistrictsDto>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<DistrictsDto>>.Failure($"Failed to fetch districts: {ex.Message}");
            }
        }
    }
}
