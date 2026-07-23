using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HortiAms.Shared.Models.Attendance
{
    public class AttendanceModel
    {
        public long AttendanceId { get; set; }
        [Required(ErrorMessage = "Employee is required")]
        public long DistrictId { get; set; }
        [Required(ErrorMessage = "District is required")]
        public string EmployeeCode { get; set; } = "";
        public string EmployeeName { get; set; } = "";
        [Range(1, 12, ErrorMessage = "Invalid month")]
        public int AttendanceMonth { get; set; } = DateTime.Now.Month;
        [Range(2023, 2100, ErrorMessage = "Invalid year")]
        public int AttendanceYear { get; set; } = DateTime.Now.Year;
        [Range(1, 31, ErrorMessage = "Total days must be between 1 and 31")]
        public int TotalDaysInMonth { get; set; }
        [Range(0, 31, ErrorMessage = "Present days cannot be negative")]
        public int PresentDays { get; set; }
        [Range(0, 25, ErrorMessage = "Casual leave this month cannot exceed 25")]
        public int CasualLeaveThisMonth { get; set; }
        [Range(0, 25, ErrorMessage = "Total casual leave taken cannot exceed 25")]
        public int CasualLeaveTakenTotal { get; set; }
        [Range(0, 3, ErrorMessage = "Optional leave this month cannot exceed 3")]
        public int OptionalLeaveThisMonth { get; set; }
        [Range(0, 3, ErrorMessage = "Total optional leave taken cannot exceed 3")]
        public int OptionalLeaveTakenTotal { get; set; }
        public int? AbsentDaysDb { get; set; }
        public int? PaidDaysDb { get; set; }
        public int AbsentDays =>
            AbsentDaysDb ?? Math.Max(0, TotalDaysInMonth - PresentDays - CasualLeaveThisMonth - OptionalLeaveThisMonth);
        public int PaidDays =>
            PaidDaysDb ?? Math.Max(0, PresentDays + CasualLeaveThisMonth + OptionalLeaveThisMonth);
        public int? CasualLeaveRemainingDb { get; set; }
        public int? OptionalLeaveRemainingDb { get; set; }
        public int CasualLeaveRemaining => CasualLeaveRemainingDb ?? Math.Max(0, 25 - CasualLeaveTakenTotal);
        public int OptionalLeaveRemaining => OptionalLeaveRemainingDb ?? Math.Max(0, 3 - OptionalLeaveTakenTotal);
        public string? IPAddress { get; set; }
        public string? CreatedBy { get; set; }
        public string? UpdatedBy { get; set; }
        public string? Remark { get; set; }
        public string PostNameEng { get; set; } = "";
        public string PostNameHin { get; set; } = "";
    }
}
