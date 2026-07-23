using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Employee;
using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Interfaces.Employee
{
    public interface IEmployeeService
    {
        Task<Result<int>> SaveAsync(EmployeeModel model);
        Task<Result<List<EmployeeModel>>> GetAllAsync();
        Task<Result<EmployeeModel>> GetByIdAsync(long employeeId);
        Task<Result<List<EmployeeModel>>> GetByDistrictIdAsync(string districtId);
        Task<Result<int>> DeleteAsync(long employeeId);
    }
}
