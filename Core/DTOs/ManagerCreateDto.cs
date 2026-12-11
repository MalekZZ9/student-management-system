using System;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class ManagerCreateDto
    {
        [Range(1, int.MaxValue)]
        public int PersonId { get; set; }

        [Range(1, int.MaxValue)]
        public int SchoolId { get; set; }

        [Required]
        public DateOnly HireDate { get; set; }

        [Range(typeof(decimal), "0.01", "999999.99")]
        public decimal Salary { get; set; }
    }
}
