using System;

namespace Core.DTOs
{
    public class TeacherResponseDto
    {
        public int TeacherId { get; set; }
        public int PersonId { get; set; }
        public int SchoolId { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public DateOnly HireDate { get; set; }
        public decimal Salary { get; set; }
    }
}
