using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class ClassSubjectCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ClassId { get; set; }
        [Range(1, int.MaxValue)]
        public int SubjectId { get; set; }
        [Range(1, int.MaxValue)]
        public int TeacherId { get; set; }
    }
}
