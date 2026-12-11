using System;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class ExamCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ClassSubjectId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string ExamType { get; set; } = string.Empty;

        [Required]
        public DateOnly ExamDate { get; set; }

        [Range(typeof(decimal), "0.01", "999.99")]
        public decimal MaxScore { get; set; }
    }
}
