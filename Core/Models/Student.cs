using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Models;

[Index(nameof(PersonId), IsUnique = true)]
public class Student
{
    [Key]
    public int StudentId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;

    [Required]
    public int ClassId { get; set; }

    [ForeignKey(nameof(ClassId))]
    public Class Class { get; set; } = null!;

    [Required]
    public DateOnly EnrollmentDate { get; set; }

    [Required]
    [MaxLength(20)]
    public string Status { get; set; } = string.Empty;

    public List<StudentParent> StudentParents { get; set; } = new();
    public List<ExamResult> ExamResults { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();
}
