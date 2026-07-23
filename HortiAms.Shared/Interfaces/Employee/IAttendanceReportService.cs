using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Employee;
using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Interfaces.Employee
{
    public interface IAttendanceReportService
    {
        Task<Result<AttendanceReportModel>> GetByDistrictMonthAsync(string districtId, int month, int year);
        Task<Result<long>> SaveAsync(AttendanceReportModel report);
    }
}
