using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class MaintenanceRequestDto
    {
        public int? Id { get; set; }
        public string ProblemDescription { get; set; } = string.Empty;
        public string Priority { get; set; } = "Середній";
        public string Status { get; set; } = "Відкрита";
        public DateTime CreatedTime { get; set; } = DateTime.UtcNow;
        public DateTime? ClosedTime { get; set; }
        public int RoomId { get; set; }
        public int? TechnicianId { get; set; }
        public int? GuestId { get; set; }
    }
}
