using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Core.Models;

[Table("Payments")]
public class Payment
{
    [Key]
    public int PaymentId { get; set; }

    [Required]
    public int StudentId { get; set; }

    [ForeignKey(nameof(StudentId))]
    public Student Student { get; set; } = null!;

    public int? ParentId { get; set; }

    [ForeignKey(nameof(ParentId))]
    public Parent? Parent { get; set; }

    [Required]
    [Range(typeof(decimal), "0.01", "9999.99")]
    [Column(TypeName = "decimal(6,2)")]
    public decimal Amount { get; set; }

    [Required]
    public DateTime PaymentDate { get; set; }

    [Required]
    [MaxLength(30)]
    public string PaymentType { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Method { get; set; } = string.Empty;
}
