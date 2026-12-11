using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models;

public class Class
{
    [Key]
    public int ClassId { get; set; }

    [Required]
    public int SchoolId { get; set; }

    [ForeignKey(nameof(SchoolId))]
    public School School { get; set; } = null!;

    [Required]
    public int GradeLevel { get; set; }

    [Required]
    [MaxLength(10)]
    public string Section { get; set; } = string.Empty;

    [Required]
    [MaxLength(9)]
    public string AcademicYear { get; set; } = string.Empty;

    public List<Student> Students { get; set; } = new();
    public List<ClassSubject> ClassSubjects { get; set; } = new();
}
