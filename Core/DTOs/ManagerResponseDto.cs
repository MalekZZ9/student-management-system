using System;

namespace Core.DTOs
{
    public class ManagerResponseDto
    {
        public int ManagerId { get; set; }
        public int PersonId { get; set; }
        public int SchoolId { get; set; }
        public DateOnly HireDate { get; set; }
        public decimal Salary { get; set; }
    }
}
