using Dapper;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Common;
using HortiAms.Api.Services.Dashboard;
using HortiAms.Shared.Models.Attendance;

namespace HortiAms.Api.Services.Dashboard
{
    public interface IAttendanceSummaryService
    {
        Task<Result<List<AttendanceModel>>> GetEmployeeWiseSummaryAsync(string districtId, int month, int year);
        Task<Result<Dictionary<string, List<AttendanceModel>>>> GetEmployeeWiseSummaryForAllDistrictsAsync(int month, int year);
    }

    public class AttendanceSummaryService(DapperContext db) : IAttendanceSummaryService
    {
        public async Task<Result<List<AttendanceModel>>> GetEmployeeWiseSummaryAsync(string districtId, int month, int year)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                const string sql = """
                SELECT
                    a.EmployeeCode,
                    a.AttendanceMonth,
                    a.AttendanceYear,
                    a.PresentDays,
                    a.CasualLeaveThisMonth,
                    a.CasualLeaveTakenTotal,
                    a.OptionalLeaveThisMonth,
                    a.OptionalLeaveTakenTotal,
                    a.Remark,
                    e.EmployeeName,
                    ep.postname_en AS PostNameEng,
                    ep.postname_hi AS PostNameHin,
                    DAY(LAST_DAY(STR_TO_DATE(CONCAT(@Year, '-', @Month, '-01'), '%Y-%m-%d'))) AS TotalDaysInMonth,
                    a.AbsentDays                           AS AbsentDaysDb,
                    a.PaidDays                             AS PaidDaysDb,
                    25 - a.CasualLeaveTakenTotal           AS CasualLeaveRemainingDb,
                    3  - a.OptionalLeaveTakenTotal         AS OptionalLeaveRemainingDb
                FROM employee_attendance a
                JOIN mas_employees     e  ON a.EmployeeCode    = e.EmployeeCode
                LEFT JOIN mas_employeeposts ep ON ep.postcode = e.PostCode
                WHERE e.DistrictId      = @DistrictId
                  AND a.AttendanceMonth = @Month
                  AND a.AttendanceYear  = @Year
                  AND (a.IsDeleted = 0 OR a.IsDeleted IS NULL)
                ORDER BY e.EmployeeCode
                """;
                var result = await connection.QueryAsync<AttendanceModel>(
                    sql, new { DistrictId = districtId, Month = month, Year = year });
                return Result<List<AttendanceModel>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<AttendanceModel>>.Failure($"Failed to fetch summary: {ex.Message}");
            }
        }

        public async Task<Result<Dictionary<string, List<AttendanceModel>>>> GetEmployeeWiseSummaryForAllDistrictsAsync(int month, int year)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                const string sql = """
                SELECT
                    e.DistrictId                           AS DistrictId,
                    a.EmployeeCode,
                    a.AttendanceMonth,
                    a.AttendanceYear,
                    a.PresentDays,
                    a.CasualLeaveThisMonth,
                    a.CasualLeaveTakenTotal,
                    a.OptionalLeaveThisMonth,
                    a.OptionalLeaveTakenTotal,
                    a.Remark,
                    e.EmployeeName,
                    ep.postname_en AS PostNameEng,
                    ep.postname_hi AS PostNameHin,
                    DAY(LAST_DAY(STR_TO_DATE(CONCAT(@Year, '-', @Month, '-01'), '%Y-%m-%d'))) AS TotalDaysInMonth,
                    a.AbsentDays                           AS AbsentDaysDb,
                    a.PaidDays                             AS PaidDaysDb,
                    25 - a.CasualLeaveTakenTotal           AS CasualLeaveRemainingDb,
                    3  - a.OptionalLeaveTakenTotal         AS OptionalLeaveRemainingDb
                FROM employee_attendance a
                JOIN mas_employees     e  ON a.EmployeeCode    = e.EmployeeCode
                LEFT JOIN mas_employeeposts ep ON ep.postcode = e.PostCode
                WHERE a.AttendanceMonth = @Month
                  AND a.AttendanceYear  = @Year
                  AND (a.IsDeleted = 0 OR a.IsDeleted IS NULL)
                ORDER BY e.DistrictId, e.EmployeeCode
                """;

                var rows = await connection.QueryAsync<AttendanceModel>(sql, new { Month = month, Year = year });

                var grouped = rows
                    .GroupBy(r => r.DistrictId.ToString())
                    .ToDictionary(g => g.Key, g => g.ToList());

                return Result<Dictionary<string, List<AttendanceModel>>>.Success(grouped);
            }
            catch (Exception ex)
            {
                return Result<Dictionary<string, List<AttendanceModel>>>.Failure($"Failed to fetch summaries: {ex.Message}");
            }
        }
    }
}
