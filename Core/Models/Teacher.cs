using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Models;

[Index(nameof(PersonId), IsUnique = true)]
public class Teacher
{
    [Key]
    public int TeacherId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;

    [Required]
    public int SchoolId { get; set; }

    [ForeignKey(nameof(SchoolId))]
    public School School { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Specialization { get; set; } = string.Empty;

    [Required]
    public DateOnly HireDate { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "999999.99")]
    [Column(TypeName = "decimal(8,2)")]
    public decimal Salary { get; set; }

    public List<ClassSubject> ClassSubjects { get; set; } = new();
}
