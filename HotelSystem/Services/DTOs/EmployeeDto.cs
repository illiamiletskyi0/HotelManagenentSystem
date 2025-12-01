using System;
using System.Collections.Generic;
using System.Text;

namespace Services.DTOs
{
    public class EmployeeDto
    {
        public int? Id { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Активний";
        public DateTime HireDate { get; set; } = DateTime.UtcNow;
    }
}
