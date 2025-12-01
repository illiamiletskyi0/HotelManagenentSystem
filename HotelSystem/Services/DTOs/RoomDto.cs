using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class RoomDto
    {
        public int? Id { get; set; }
        public string RoomNumber { get; set; } = string.Empty;
        public int Floor { get; set; }
        public string Type { get; set; } = "Стандартний";
        public string Description { get; set; } = string.Empty;
        public int MaxGuests { get; set; }
        public string Characteristics { get; set; } = string.Empty;
        public string Status { get; set; } = "Вільний";
        public decimal PricePerDay { get; set; }
    }
}
