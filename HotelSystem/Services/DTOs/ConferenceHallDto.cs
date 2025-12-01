using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class ConferenceHallDto
    {
        public int Id { get; set; }
        public string HallName { get; set; } = string.Empty;
        public int Capacity { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Equipment { get; set; } = string.Empty;
        public decimal RentalCost { get; set; }
        public string Status { get; set; } = "Вільний";
    }
}
