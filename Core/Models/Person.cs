using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace Core.Models
{
    [Index(nameof(NationalNo), IsUnique = true)]
    public class Person
    {
        [Key]
        public int PersonId { get; set; }

        [Required]
        [MaxLength(20)]
        public string NationalNo { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        [MaxLength(50)]
        public string LastName { get; set; } = string.Empty;

        [Required]
        public DateOnly DateOfBirth { get; set; }

        [Required]
        [MaxLength(1)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [MaxLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [MaxLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [MaxLength(250)]
        public string Address { get; set; } = string.Empty;

        public Manager? Manager { get; set; }
        public Parent? Parent { get; set; }
        public Student? Student { get; set; }
        public Teacher? Teacher { get; set; }
        public UserAccount? UserAccount { get; set; }
    }
}
