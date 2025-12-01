using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class GroupDto
    {
        public int Id { get; set; }
        public string GroupName { get; set; } = string.Empty;
        public int NumberOfPeople { get; set; }
        public string Status { get; set; } = "Активний";
        public string TechnicalRequirements { get; set; } = string.Empty;
        public DateTime EventStartTime { get; set; }
        public DateTime EventEndTime { get; set; }
        public int? ConferenceHallId { get; set; }
        public int? OrganizerGuestId { get; set; }
    }
}
