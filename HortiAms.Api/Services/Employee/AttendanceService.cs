using Dapper;
using HortiAms.Api.Common;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Common;
using HortiAms.Api.Services.Employee;
using HortiAms.Shared.Models.Attendance;

namespace HortiAms.Api.Services.Employee
{
    public interface IAttendanceService
    {
        Task<Result<int>> SaveAsync(AttendanceModel model);
        Task<Result<AttendanceModel>> GetByEmployeeMonthAsync(string employeeCode, int month, int year);
        Task<int> GetEmployeeCasualLeaveTotalAsync(string employeeCode);
        Task<int> GetEmployeeOptionalLeaveTotalAsync(string employeeCode);
        Task<string?> GetEmployeeDistrictIdAsync(string employeeCode);
    }

    public class AttendanceService(DapperContext db, IHttpContextAccessor httpContextAccessor) : IAttendanceService
    {
        public async Task<Result<int>> SaveAsync(AttendanceModel model)
        {
            try
            {
                model.IPAddress = IpAddressHelper.GetClientIp(httpContextAccessor.HttpContext);
                using var connection = db.CreateConnection_HorticultureAMSConn();
                connection.Open();
                using var transaction = connection.BeginTransaction();

                // Get employee's district
                const string districtSql = """
                SELECT DistrictId
                FROM mas_employees
                WHERE EmployeeCode = @EmployeeCode
                """;

                var districtId = await connection.ExecuteScalarAsync<int>(
                    districtSql,
                    new { model.EmployeeCode },
                    transaction);

                // Check whether a later month's report has already been uploaded
                const string lockSql = """
                SELECT EXISTS
                (
                    SELECT 1
                    FROM employee_attendance_reports
                    WHERE DistrictId = @DistrictId
                      AND
                      (
                            AttendanceYear > @Year
                         OR (
                                AttendanceYear = @Year
                            AND AttendanceMonth > @Month
                            )
                      )
                );
                """;

                bool isLocked = await connection.ExecuteScalarAsync<bool>(
                    lockSql,
                    new
                    {
                        DistrictId = districtId,
                        Year = model.AttendanceYear,
                        Month = model.AttendanceMonth
                    },
                    transaction);

                if (isLocked)
                {
                    transaction.Rollback();

                    return Result<int>.Failure(
                        "Attendance cannot be modified because attendance for a later month has already been finalized.");
                }

                try
                {
                    int rows;

                    if (model.AttendanceId == 0)
                    {
                        const string sql = """
                        INSERT INTO employee_attendance
                        (
                            EmployeeCode, AttendanceMonth, AttendanceYear,
                            TotalDaysInMonth, PresentDays,
                            CasualLeaveThisMonth, CasualLeaveTakenTotal,
                            OptionalLeaveThisMonth, OptionalLeaveTakenTotal,
                            Remark, CreatedBy, CreatedAt, IPAddress
                        )
                        VALUES
                        (
                            @EmployeeCode, @AttendanceMonth, @AttendanceYear,
                            @TotalDaysInMonth, @PresentDays,
                            @CasualLeaveThisMonth, @CasualLeaveTakenTotal,
                            @OptionalLeaveThisMonth, @OptionalLeaveTakenTotal,
                            @Remark, @CreatedBy, NOW(), @IPAddress
                        )
                        """;
                        rows = await connection.ExecuteAsync(sql, model, transaction);
                    }
                    else
                    {
                        const string sql = """
                        UPDATE employee_attendance SET
                            TotalDaysInMonth        = @TotalDaysInMonth,
                            PresentDays             = @PresentDays,
                            CasualLeaveThisMonth    = @CasualLeaveThisMonth,
                            CasualLeaveTakenTotal   = @CasualLeaveTakenTotal,
                            OptionalLeaveThisMonth  = @OptionalLeaveThisMonth,
                            OptionalLeaveTakenTotal = @OptionalLeaveTakenTotal,
                            Remark                  = @Remark,
                            UpdatedBy               = @UpdatedBy,
                            UpdatedAt               = NOW(),
                            IPAddress               = @IPAddress
                        WHERE AttendanceId = @AttendanceId
                        """;
                        rows = await connection.ExecuteAsync(sql, model, transaction);
                    }

                    const string updateEmployeeSql = """
                    UPDATE mas_employees SET
                        CasualLeaveTakenTotal = @CasualLeaveTakenTotal,
                        OptionalLeaveTakenTotal = @OptionalLeaveTakenTotal
                    WHERE EmployeeCode = @EmployeeCode
                    """;
                    await connection.ExecuteAsync(updateEmployeeSql, model, transaction);

                    transaction.Commit();
                    return Result<int>.Success(rows);
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to save attendance: {ex.Message}");
            }
        }

        public async Task<Result<AttendanceModel>> GetByEmployeeMonthAsync(string employeeCode, int month, int year)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                const string sql = """
                SELECT a.*, e.EmployeeName
                FROM employee_attendance a
                JOIN mas_employees e ON a.EmployeeCode = e.EmployeeCode
                WHERE a.EmployeeCode    = @EmployeeCode
                  AND a.AttendanceMonth = @Month
                  AND a.AttendanceYear  = @Year
                ORDER BY a.EmployeeCode
                """;
                var result = await connection.QueryFirstOrDefaultAsync<AttendanceModel>(
                    sql, new { EmployeeCode = employeeCode, Month = month, Year = year });
                return result is not null
                    ? Result<AttendanceModel>.Success(result)
                    : Result<AttendanceModel>.Failure("No record found.");
            }
            catch (Exception ex)
            {
                return Result<AttendanceModel>.Failure($"Failed to fetch attendance: {ex.Message}");
            }
        }

        public async Task<int> GetEmployeeCasualLeaveTotalAsync(string employeeCode)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                const string sql = "SELECT IFNULL(CasualLeaveTakenTotal, 0) FROM mas_employees WHERE EmployeeCode = @EmployeeCode";
                return await connection.ExecuteScalarAsync<int>(sql, new { EmployeeCode = employeeCode });
            }
            catch { return 0; }
        }

        public async Task<int> GetEmployeeOptionalLeaveTotalAsync(string employeeCode)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                const string sql = "SELECT IFNULL(OptionalLeaveTakenTotal, 0) FROM mas_employees WHERE EmployeeCode = @EmployeeCode";
                return await connection.ExecuteScalarAsync<int>(sql, new { EmployeeCode = employeeCode });
            }
            catch { return 0; }
        }

        /// <summary>Used by the controller to verify a District-role caller owns this employee before saving attendance.</summary>
        public async Task<string?> GetEmployeeDistrictIdAsync(string employeeCode)
        {
            using var connection = db.CreateConnection_HorticultureAMSConn();
            const string sql = "SELECT DistrictId FROM mas_employees WHERE EmployeeCode = @EmployeeCode";
            return await connection.ExecuteScalarAsync<string>(sql, new { EmployeeCode = employeeCode });
        }

    }
}
