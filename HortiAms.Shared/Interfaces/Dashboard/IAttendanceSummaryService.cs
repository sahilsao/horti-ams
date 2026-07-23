using HortiAms.Shared.Common;
using HortiAms.Shared.Models.Attendance;
using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Interfaces.Dashboard
{
    public interface IAttendanceSummaryService
    {
        Task<Result<List<AttendanceModel>>> GetEmployeeWiseSummaryAsync(string districtId, int month, int year);
        Task<Result<Dictionary<string, List<AttendanceModel>>>> GetEmployeeWiseSummaryForAllDistrictsAsync(int month, int year);
    }
}
