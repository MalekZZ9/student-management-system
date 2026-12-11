using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IPaymentService
    {
        List<PaymentResponseDto> GetAllPayments();
        PaymentResponseDto? GetPaymentById(int id);
        PaymentResponseDto AddPayment(PaymentCreateDto dto);
        PaymentResponseDto? UpdatePayment(int id, PaymentCreateDto dto);
        int DeletePayment(int id);
        PaginatedPaymentResponseDto SearchPayments(
            int? studentId, int? parentId, string? paymentType,
            int page, int pageSize, bool descending);
    }
}
