using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class StudentParentCreateDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }
        [Range(1, int.MaxValue)]
        public int ParentId { get; set; }
        [Required]
        [MaxLength(20)]
        public string Relationship { get; set; } = string.Empty;
    }
}
