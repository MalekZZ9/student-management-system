using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Models;

[PrimaryKey(nameof(StudentId), nameof(ParentId))]
public class StudentParent
{
    [Required]
    public int StudentId { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; } = null!;

    [Required]
    public int ParentId { get; set; }

    [ForeignKey(nameof(ParentId))]
    public Parent Parent { get; set; } = null!;

    [Required]
    [MaxLength(20)]
    public string Relationship { get; set; } = string.Empty;
}
