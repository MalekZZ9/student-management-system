using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class ClassCreateDto
    {
        [Range(1, int.MaxValue)]
        public int SchoolId { get; set; }

        [Range(1, int.MaxValue)]
        public int GradeLevel { get; set; }

        [Required]
        [MaxLength(10)]
        public string Section { get; set; } = string.Empty;

        [Required]
        [MaxLength(9)]
        public string AcademicYear { get; set; } = string.Empty;
    }
}
