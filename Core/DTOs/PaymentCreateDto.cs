using System;
using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class PaymentCreateDto
    {
        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }
        public int? ParentId { get; set; }
        [Range(typeof(decimal), "0.01", "9999.99")]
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
}
