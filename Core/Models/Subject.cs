using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace Core.Models;

[Index(nameof(Name), IsUnique = true)]
public class Subject
{
    [Key]
    public int SubjectId { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Description { get; set; } = string.Empty;

    public List<ClassSubject> ClassSubjects { get; set; } = new();
}
