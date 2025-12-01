using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class ReservationDto
    {
        public int? Id { get; set; }
        public DateTime CheckInDate { get; set; }
        public DateTime CheckOutDate { get; set; }
        public string TariffType { get; set; } = "Не гнучкий";
        public string Status { get; set; } = "Активне";
        public int GuestCount { get; set; }
        public string SpecialRequests { get; set; } = string.Empty;
        public string BookingSource { get; set; } = "Онлайн";
        public int GuestId { get; set; }
        public int RoomId { get; set; }
        public int? GroupId { get; set; }
    }
}
