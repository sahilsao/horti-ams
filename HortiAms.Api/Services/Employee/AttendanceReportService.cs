using Dapper;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Common;
using HortiAms.Api.Services.Employee;
using HortiAms.Shared.Models.Employee;

namespace HortiAms.Api.Services.Employee
{
    public interface IAttendanceReportService
    {
        Task<Result<AttendanceReportModel>> GetByDistrictMonthAsync(string districtId, int month, int year);
        Task<Result<long>> SaveAsync(AttendanceReportModel report);
    }
    public class AttendanceReportService(DapperContext db) : IAttendanceReportService
    {
        public async Task<Result<AttendanceReportModel>> GetByDistrictMonthAsync(string districtId, int month, int year)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                const string sql = """
                SELECT ReportId, DistrictId, AttendanceMonth, AttendanceYear,
                       FilePath, FileName, UploadedOn, UploadedBy
                FROM employee_attendance_reports
                WHERE DistrictId = @districtId
                  AND AttendanceMonth = @month
                  AND AttendanceYear = @year
                ORDER BY UploadedOn DESC
                LIMIT 1
                """;
                var result = await connection.QueryFirstOrDefaultAsync<AttendanceReportModel>(
                    sql, new { districtId, month, year });
                return result is not null
                    ? Result<AttendanceReportModel>.Success(result)
                    : Result<AttendanceReportModel>.Failure("No report uploaded yet.");
            }
            catch (Exception ex)
            {
                return Result<AttendanceReportModel>.Failure($"Lookup failed: {ex.Message}");
            }
        }

        public async Task<Result<long>> SaveAsync(AttendanceReportModel report)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                const string checkSql = """
                SELECT ReportId FROM employee_attendance_reports
                WHERE DistrictId = @DistrictId AND AttendanceMonth = @AttendanceMonth AND AttendanceYear = @AttendanceYear
                """;
                var existingId = await connection.QueryFirstOrDefaultAsync<long?>(checkSql, report);

                if (existingId.HasValue)
                {
                    const string updateSql = """
                    UPDATE employee_attendance_reports
                    SET FilePath = @FilePath, FileName = @FileName, UploadedBy = @UploadedBy, UploadedOn = NOW()
                    WHERE ReportId = @ReportId
                    """;
                    await connection.ExecuteAsync(updateSql, new
                    {
                        report.FilePath,
                        report.FileName,
                        report.UploadedBy,
                        ReportId = existingId.Value
                    });
                    return Result<long>.Success(existingId.Value);
                }
                else
                {
                    const string insertSql = """
                    INSERT INTO employee_attendance_reports
                        (DistrictId, AttendanceMonth, AttendanceYear, FilePath, FileName, UploadedBy)
                    VALUES (@DistrictId, @AttendanceMonth, @AttendanceYear, @FilePath, @FileName, @UploadedBy);
                    SELECT LAST_INSERT_ID();
                    """;
                    var newId = await connection.QuerySingleAsync<long>(insertSql, report);
                    return Result<long>.Success(newId);
                }
            }
            catch (Exception ex)
            {
                return Result<long>.Failure($"Failed to save report record: {ex.Message}");
            }
        }
    }
}
