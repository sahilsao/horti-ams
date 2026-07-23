using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace HortiAms.Shared.Models.Employee
{
    public class EmployeeModel
    {
        public long EmployeeId { get; set; }
        public string? EmployeeCode { get; set; }

        [Required(ErrorMessage = "District/Office is required | जिला/कार्यालय आवश्यक है")]
        public string? DistrictId { get; set; }
        public string? BlockCode { get; set; }
        [Required(ErrorMessage = "Post is required | पद आवश्यक है")]
        public string? PostCode { get; set; }

        [Required(ErrorMessage = "Employee name is required | कर्मचारी का नाम आवश्यक है")]
        public string? EmployeeName { get; set; }
        [Required(ErrorMessage = "Father's name is required | पिता का नाम आवश्यक है")]
        public string? EmployeeFatherName { get; set; }
        [Required(ErrorMessage = "Mobile number is required | मोबाइल नंबर आवश्यक है")]
        [RegularExpression(@"^[6-9]\d{9}$", ErrorMessage = "Enter a valid 10-digit mobile number | वैध 10 अंकों का मोबाइल नंबर दर्ज करें")]
        public string? EmployeeMobileNumber { get; set; }

        public int CasualLeaveTakenTotal { get; set; } = 0;
        public int OptionalLeaveTakenTotal { get; set; } = 0;

        public string IPAddress { get; set; } = string.Empty;

        public string DistrictName { get; set; } = string.Empty;
        public string DistrictNameHindi { get; set; } = string.Empty;
        public string BlockNameEng { get; set; } = string.Empty;
        public string BlockNameHin { get; set; } = string.Empty;
        public string PostNameEng { get; set; } = string.Empty;
        public string PostNameHin { get; set; } = string.Empty;
    }
}
