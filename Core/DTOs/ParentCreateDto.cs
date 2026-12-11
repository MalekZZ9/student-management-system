using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class ParentCreateDto
    {
        [Range(1, int.MaxValue)]
        public int PersonId { get; set; }

        [Required]
        [MaxLength(100)]
        public string Occupation { get; set; } = string.Empty;
    }
}
