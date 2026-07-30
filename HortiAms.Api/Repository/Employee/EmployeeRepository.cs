using Dapper;
using HortiAms.Api.Common;
using HortiAms.Api.Data.Contexts;
using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Employee;

namespace HortiAms.Api.Repository.Employee
{
    public interface IEmployeeRepository
    {
        Task<Result<int>> SaveAsync(EmployeeModel model);
        Task<Result<List<EmployeeModel>>> GetAllAsync();
        Task<Result<EmployeeModel>> GetByIdAsync(long employeeId);
        Task<Result<List<EmployeeModel>>> GetByDistrictIdAsync(string districtId);
        Task<Result<int>> DeleteAsync(long employeeId);
    }
    public class EmployeeRepository(DapperContext db, IHttpContextAccessor httpContextAccessor) : IEmployeeRepository
    {
        private const string PostJoins = """
        LEFT JOIN mas_employeeposts emp ON e.PostCode = emp.postcode
        """;

        private const string PostColumns = """
        emp.postname_en AS PostNameEng,
        emp.postname_hi AS PostNameHin
        """;

        private const string EmployeeSelectBase = """
        SELECT 
            e.EmployeeId,
            e.EmployeeCode,
            e.DistrictId,
            e.BlockCode,
            e.PostCode,
            e.EmployeeName,
            e.EmployeeFatherName,
            e.MobileNumber AS EmployeeMobileNumber,
            e.CasualLeaveTakenTotal,
            e.OptionalLeaveTakenTotal,
            md.district_name_en AS DistrictName,
            md.district_name_hi AS DistrictNameHindi,
            mb.BlockNameEng,
            mb.BlockNameHin,
        """;

        private const string EmployeeFromJoins = """
        FROM mas_employees e
        LEFT JOIN mas_district_office md ON e.DistrictId = md.district_id
        LEFT JOIN mas_block mb ON e.BlockCode = mb.BlockCode
        """;

        public async Task<Result<int>> SaveAsync(EmployeeModel model)
        {
            try
            {
                model.IPAddress = IpAddressHelper.GetClientIp(httpContextAccessor.HttpContext);
                var actor = httpContextAccessor.HttpContext?.User.Identity?.Name ?? "Admin";

                using var connection = db.CreateConnection_HorticultureAMSConn();

                if (model.EmployeeId == 0)
                {
                    const string codeSql = "SELECT COALESCE(MAX(EmployeeId),0) + 1 FROM mas_employees";
                    var nextId = await connection.ExecuteScalarAsync<long>(codeSql);
                    model.EmployeeCode = $"EMP{nextId:D3}";

                    const string insertSql = """
                    INSERT INTO mas_employees
                    (
                        EmployeeCode, DistrictId, BlockCode, PostCode,
                        EmployeeName, EmployeeFatherName, MobileNumber, CasualLeaveTakenTotal, OptionalLeaveTakenTotal,
                        CreatedBy, IPAddress
                    )
                    VALUES
                    (
                        @EmployeeCode, @DistrictId, @BlockCode, @PostCode,
                        @EmployeeName, @EmployeeFatherName, @EmployeeMobileNumber, @CasualLeaveTakenTotal, @OptionalLeaveTakenTotal,
                        @CreatedBy, @IPAddress
                    )
                    """;
                    var rows = await connection.ExecuteAsync(insertSql, new
                    {
                        model.EmployeeCode,
                        model.DistrictId,
                        model.BlockCode,
                        model.PostCode,
                        model.EmployeeName,
                        model.EmployeeFatherName,
                        model.EmployeeMobileNumber,
                        model.CasualLeaveTakenTotal,
                        model.OptionalLeaveTakenTotal,
                        CreatedBy = actor,
                        model.IPAddress
                    });
                    return Result<int>.Success(rows);
                }
                else
                {
                    const string updateSql = """
                    UPDATE mas_employees
                    SET
                        DistrictId       = @DistrictId,
                        BlockCode        = @BlockCode,
                        PostCode  = @PostCode,
                        EmployeeName     = @EmployeeName,
                        EmployeeFatherName = @EmployeeFatherName,
                        MobileNumber     = @EmployeeMobileNumber,
                        CasualLeaveTakenTotal = @CasualLeaveTakenTotal,
                        OptionalLeaveTakenTotal = @OptionalLeaveTakenTotal,
                        UpdatedBy        = @UpdatedBy,
                        UpdatedAt        = NOW(),
                        IPAddress        = @IPAddress
                    WHERE EmployeeId = @EmployeeId 
                    """;
                    var rows = await connection.ExecuteAsync(updateSql, new
                    {
                        model.DistrictId,
                        model.BlockCode,
                        model.PostCode,
                        model.EmployeeName,
                        model.EmployeeFatherName,
                        model.EmployeeMobileNumber,
                        model.CasualLeaveTakenTotal,
                        model.OptionalLeaveTakenTotal,
                        UpdatedBy = actor,
                        model.IPAddress,
                        model.EmployeeId
                    });
                    return Result<int>.Success(rows);
                }
            }
            catch (Exception ex)
            {
                return Result<int>.Failure($"Failed to save employee: {ex.Message}");
            }
        }

        public async Task<Result<List<EmployeeModel>>> GetAllAsync()
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                var sql = $"""
                {EmployeeSelectBase}
                {PostColumns}
                {EmployeeFromJoins}
                {PostJoins}
                WHERE e.IsDeleted = 0
                ORDER BY e.EmployeeId DESC
                """;
                var result = await connection.QueryAsync<EmployeeModel>(sql);
                return Result<List<EmployeeModel>>.Success(result.ToList());
            }
            catch (Exception ex)
            {
                return Result<List<EmployeeModel>>.Failure($"Failed to fetch employees: {ex.Message}");
            }
        }

        public async Task<Result<EmployeeModel>> GetByIdAsync(long employeeId)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                var sql = $"""
                {EmployeeSelectBase}
                {PostColumns}
                {EmployeeFromJoins}
                {PostJoins}
                WHERE e.EmployeeId = @EmployeeId
                """;
                var employee = await connection.QueryFirstOrDefaultAsync<EmployeeModel>(sql, new { EmployeeId = employeeId });
                return employee is not null
                    ? Result<EmployeeModel>.Success(employee)
                    : Result<EmployeeModel>.Failure($"Employee {employeeId} not found.");
            }
            catch (Exception ex)
            {
                return Result<EmployeeModel>.Failure($"Failed to fetch employee: {ex.Message}");
            }
        }

        public async Task<Result<List<EmployeeModel>>> GetByDistrictIdAsync(string districtId)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                var sql = $"""
                {EmployeeSelectBase}
                {PostColumns}
                {EmployeeFromJoins}
                {PostJoins}
                WHERE e.DistrictId = @DistrictId
                ORDER BY e.EmployeeId DESC
                """;
                var result = await connection.QueryAsync<EmployeeModel>(sql, new { DistrictId = districtId });
                return result.Any()
                    ? Result<List<EmployeeModel>>.Success(result.ToList())
                    : Result<List<EmployeeModel>>.Failure($"No employees found for District {districtId}.");
            }
            catch (Exception ex)
            {
                return Result<List<EmployeeModel>>.Failure($"Failed to fetch employees by district: {ex.Message}");
            }
        }

        public async Task<Result<int>> DeleteAsync(long employeeId)
        {
            try
            {
                using var connection = db.CreateConnection_HorticultureAMSConn();
                connection.Open();
                using var transaction = connection.BeginTransaction();

                try
                {
                    const string getCodeSql = "SELECT EmployeeCode FROM mas_employees WHERE EmployeeId = @EmployeeId";
                    var employeeCode = await connection.ExecuteScalarAsync<string>(
                        getCodeSql, new { EmployeeId = employeeId }, transaction);

                    if (string.IsNullOrEmpty(employeeCode))
                        return Result<int>.Failure("Employee not found.");

                    const string deleteAttendanceSql = """
                    UPDATE employee_attendance
                    SET IsDeleted = 1, UpdatedAt = NOW()
                    WHERE EmployeeCode = @EmployeeCode
                    """;
                    await connection.ExecuteAsync(deleteAttendanceSql, new { EmployeeCode = employeeCode }, transaction);

                    const string deleteEmployeeSql = """
                    UPDATE mas_employees
                    SET IsDeleted = 1, UpdatedAt = NOW()
                    WHERE EmployeeId = @EmployeeId
                    """;
                    var rows = await connection.ExecuteAsync(deleteEmployeeSql, new { EmployeeId = employeeId }, transaction);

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
                return Result<int>.Failure($"Failed to delete employee: {ex.Message}");
            }
        }
    }
}
