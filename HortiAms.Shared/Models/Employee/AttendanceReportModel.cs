using System;
using System.Collections.Generic;
using System.Text;

namespace HortiAms.Shared.Models.Employee
{
    public class AttendanceReportModel
    {
        public long ReportId { get; set; }
        public string DistrictId { get; set; } = "";
        public int AttendanceMonth { get; set; }
        public int AttendanceYear { get; set; }
        public string FilePath { get; set; } = "";
        public string FileName { get; set; } = "";
        public DateTime UploadedOn { get; set; } = DateTime.Now;
        public string UploadedBy { get; set; } = "";
    }
}
