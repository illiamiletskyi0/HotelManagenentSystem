using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class WorkShiftDto
    {
        public int? Id { get; set; }
        public DateTime ShiftDate { get; set; }
        public string ShiftType { get; set; } = "Ранкова";
        public TimeSpan StartTime { get; set; }
        public TimeSpan EndTime { get; set; }
        public string Status { get; set; } = "Запланована";
        public int EmployeeId { get; set; }
        public int? Floor { get; set; }
    }
}
