using System.Collections.Generic;

namespace Core.DTOs
{
    public class PaginatedPaymentResponseDto
    {
        public List<PaymentResponseDto> Payments { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
