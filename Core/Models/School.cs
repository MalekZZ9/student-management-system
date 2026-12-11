using System.ComponentModel.DataAnnotations;

namespace Core.Models;

public class School
{
    [Key]
    public int SchoolId { get; set; }

    [Required]
    [MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Email { get; set; } = string.Empty;

    [Required]
    public DateOnly EstablishedDate { get; set; }

    public Manager? Manager { get; set; }
    public List<Teacher> Teachers { get; set; } = new();
    public List<Class> Classes { get; set; } = new();
}
