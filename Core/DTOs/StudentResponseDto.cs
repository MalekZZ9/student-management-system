using System;
using System.Collections.Generic;
using System.Text;

namespace Core.DTOs
{
    public class StudentResponseDto
    {
        public int StudentId { get; set; }
        public int PersonId { get; set; }
        public int ClassId { get; set; }
        public DateOnly EnrollmentDate { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
