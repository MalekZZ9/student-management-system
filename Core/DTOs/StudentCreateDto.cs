using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Core.DTOs
{
    public class StudentCreateDto
    {
        [Range(1, int.MaxValue)]
        public int PersonId { get; set; }

        [Range(1, int.MaxValue)]
        public int ClassId { get; set; }

        [Required]
        public DateOnly EnrollmentDate { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = string.Empty;
    }
}
