using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace Core.Models;

[Index(nameof(PersonId), IsUnique = true)]
public class Parent
{
    [Key]
    public int ParentId { get; set; }

    [Required]
    public int PersonId { get; set; }

    [ForeignKey(nameof(PersonId))]
    public Person Person { get; set; } = null!;

    [Required]
    [MaxLength(100)]
    public string Occupation { get; set; } = string.Empty;

    public List<StudentParent> StudentParents { get; set; } = new();
    public List<Payment> Payments { get; set; } = new();
}
