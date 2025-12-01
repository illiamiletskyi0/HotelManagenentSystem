using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class CleaningDto
    {
        public int? Id { get; set; }
        public string CleaningType { get; set; } = "Очікується";
        public DateTime ScheduledTime { get; set; }
        public DateTime? CompletedTime { get; set; }
        public string Status { get; set; } = "Заплановане";
        public int? HousekeeperId { get; set; }
        public int RoomId { get; set; }
    }
}
