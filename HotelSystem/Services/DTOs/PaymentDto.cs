using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class PaymentDto
    {
        public int? Id { get; set; }
        public string OperationType { get; set; } = "Оплата проживання";
        public decimal Amount { get; set; }
        public string PaymentMethod { get; set; } = "Карта";
        public string Currency { get; set; } = "UAH";
        public string TransactionStatus { get; set; } = "Очікування";
        public DateTime TransactionTime { get; set; } = DateTime.Now;
        public int ReservationId { get; set; }
        public int GuestId { get; set; }
    }
}
