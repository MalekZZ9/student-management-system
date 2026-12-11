using System;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class TeacherCreateDto
    {
        [Range(1, int.MaxValue)]
        public int PersonId { get; set; }

        [Range(1, int.MaxValue)]
        public int SchoolId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Specialization { get; set; } = string.Empty;

        [Required]
        public DateOnly HireDate { get; set; }

        [Range(typeof(decimal), "0.01", "999999.99")]
        public decimal Salary { get; set; }
    }
}
