using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models;

public class Exam
{
    [Key]
    public int ExamId { get; set; }

    [Required]
    public int ClassSubjectId { get; set; }

    [ForeignKey(nameof(ClassSubjectId))]
    public ClassSubject ClassSubject { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string ExamType { get; set; } = string.Empty;

    [Required]
    public DateOnly ExamDate { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "999.99")]
    [Column(TypeName = "decimal(5,2)")]
    public decimal MaxScore { get; set; }

    public List<ExamResult> ExamResults { get; set; } = new();
}
