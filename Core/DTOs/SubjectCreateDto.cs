using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class SubjectCreateDto
    {
        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;
    }
}
