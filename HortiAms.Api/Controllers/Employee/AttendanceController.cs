using HortiAms.Api.Repository.Employee;
using HortiAms.Shared.Models.Attendance;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace HortiAms.Api.Controllers.Employee
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "District")]
    public class AttendanceController(IAttendanceRepository attendanceRepository) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Save(AttendanceModel model)
        {
            var callerDistrict = User.Identity?.Name;
            var employeeDistrict = await attendanceRepository.GetEmployeeDistrictIdAsync(model.EmployeeCode);

            if (employeeDistrict is null || !string.Equals(employeeDistrict, callerDistrict, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            var result = await attendanceRepository.SaveAsync(model);
            return result.IsSuccess ? Ok(result.Value) : Problem(detail: result.Error, statusCode: 500);
        }

        [HttpGet("{employeeCode}/{month:int}/{year:int}")]
        public async Task<IActionResult> GetByEmployeeMonth(string employeeCode, int month, int year)
        {
            var callerDistrict = User.Identity?.Name;
            var employeeDistrict = await attendanceRepository.GetEmployeeDistrictIdAsync(employeeCode);

            if (employeeDistrict is null || !string.Equals(employeeDistrict, callerDistrict, StringComparison.OrdinalIgnoreCase))
                return Forbid();

            var result = await attendanceRepository.GetByEmployeeMonthAsync(employeeCode, month, year);
            return result.IsSuccess ? Ok(result.Value) : NotFound(result.Error);
        }

        [HttpGet("casual-leave-total/{employeeCode}")]
        public async Task<IActionResult> GetCasualLeaveTotal(string employeeCode)
            => Ok(await attendanceRepository.GetEmployeeCasualLeaveTotalAsync(employeeCode));

        [HttpGet("optional-leave-total/{employeeCode}")]
        public async Task<IActionResult> GetOptionalLeaveTotal(string employeeCode)
            => Ok(await attendanceRepository.GetEmployeeOptionalLeaveTotalAsync(employeeCode));

        [HttpGet("district-of/{employeeCode}")]
        public async Task<IActionResult> GetEmployeeDistrict(string employeeCode)
            => Ok(await attendanceRepository.GetEmployeeDistrictIdAsync(employeeCode));
    }
}
