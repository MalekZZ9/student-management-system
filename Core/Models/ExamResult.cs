using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Models;

[PrimaryKey(nameof(ExamId), nameof(StudentId))]
public class ExamResult
{
    [Required]
    public int ExamId { get; set; }

    [ForeignKey(nameof(ExamId))]
    public Exam Exam { get; set; } = null!;

    [Required]
    public int StudentId { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; } = null!;

    [Required]
    [Range(typeof(decimal), "0", "100.00")]
    [Column(TypeName = "decimal(5,2)")]
    public decimal Score { get; set; }
}
