using Dapper;
using HortiAms.Api.Data;
using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Attendance;

namespace HortiAms.Api.Repository.Dashboard
{


    public class AttendanceSummaryRepository(MySqlConnectionFactory dbFactory)
    {
        public async Task<Result<List<AttendanceModel>>> GetEmployeeWiseSummaryAsync(string districtId, int month, int year)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Ams);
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

        public async Task<Result<Dictionary<string, List<AttendanceModel>>>> GetEmployeeWiseSummaryForAllDistrictsAsync(int month, int year)
        {

            using var connection = dbFactory.CreateConnection(HortiDb.Ams);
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
    }
}
