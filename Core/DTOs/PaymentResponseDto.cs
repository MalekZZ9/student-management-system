using System;

namespace Core.DTOs
{
    public class PaymentResponseDto
    {
        public int PaymentId { get; set; }
        public int StudentId { get; set; }
        public int? ParentId { get; set; }
        public decimal Amount { get; set; }
        public DateTime PaymentDate { get; set; }
        public string PaymentType { get; set; } = string.Empty;
        public string Method { get; set; } = string.Empty;
    }
}
