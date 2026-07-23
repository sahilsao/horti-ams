using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Interfaces.Employee
{
    public interface IAttendanceService
    {
        Task<Result<int>> SaveAsync(AttendanceModel model);
        Task<Result<AttendanceModel>> GetByEmployeeMonthAsync(string employeeCode, int month, int year);
        Task<int> GetEmployeeCasualLeaveTotalAsync(string employeeCode);
        Task<int> GetEmployeeOptionalLeaveTotalAsync(string employeeCode);
        Task<string?> GetEmployeeDistrictIdAsync(string employeeCode);
    }
}
