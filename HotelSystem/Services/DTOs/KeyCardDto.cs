using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Text;

namespace Services.DTOs
{
    public class KeyCardDto
    {
        public int? Id { get; set; }
        public string CardCode { get; set; } = string.Empty;
        public string Status { get; set; } = "Активний";
        public int RoomId { get; set; }
        public int? GuestId { get; set; }
        public DateTime ActivationDate { get; set; } = DateTime.UtcNow;
        public DateTime ExpiryDate { get; set; }
    }
}
