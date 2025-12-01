using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class ServiceDto
    {
        public int? Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string ExecutionTime { get; set; } = string.Empty;
        public string Status { get; set; } = "Доступна";
        public decimal Price { get; set; }
    }
}
