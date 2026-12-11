using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IGenericRepository<Payment> _repository;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            IGenericRepository<Payment> repository,
            ILogger<PaymentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<PaymentResponseDto> GetAllPayments() =>
            _repository.GetAll().Select(ToResponseDto).ToList();

        public PaymentResponseDto? GetPaymentById(int id)
        {
            Payment? payment = _repository.GetById(id);
            return payment == null ? null : ToResponseDto(payment);
        }

        public PaymentResponseDto AddPayment(PaymentCreateDto dto)
        {
            Payment payment = new Payment
            {
                StudentId = dto.StudentId,
                ParentId = dto.ParentId,
                Amount = dto.Amount,
                PaymentDate = dto.PaymentDate,
                PaymentType = dto.PaymentType,
                Method = dto.Method
            };

            _repository.Add(payment);
            _logger.LogInformation("Created payment {PaymentId}", payment.PaymentId);
            return ToResponseDto(payment);
        }

        public PaymentResponseDto? UpdatePayment(int id, PaymentCreateDto dto)
        {
            Payment? payment = _repository.GetById(id);
            if (payment == null) return null;

            payment.StudentId = dto.StudentId;
            payment.ParentId = dto.ParentId;
            payment.Amount = dto.Amount;
            payment.PaymentDate = dto.PaymentDate;
            payment.PaymentType = dto.PaymentType;
            payment.Method = dto.Method;
            _repository.Update(payment);
            _logger.LogInformation("Updated payment {PaymentId}", id);
            return ToResponseDto(payment);
        }

        public int DeletePayment(int id)
        {
            Payment? payment = _repository.GetById(id);
            if (payment == null) return 0;
            int rows = _repository.Delete(payment);
            _logger.LogInformation("Deleted payment {PaymentId}", id);
            return rows;
        }

        public PaginatedPaymentResponseDto SearchPayments(
            int? studentId, int? parentId, string? paymentType,
            int page, int pageSize, bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<Payment> payments = _repository.GetAll();

            if (studentId.HasValue)
                payments = payments.Where(x => x.StudentId == studentId.Value).ToList();
            if (parentId.HasValue)
                payments = payments.Where(x => x.ParentId == parentId.Value).ToList();
            if (!string.IsNullOrWhiteSpace(paymentType))
                payments = payments.Where(x => x.PaymentType.Contains(
                    paymentType, StringComparison.OrdinalIgnoreCase)).ToList();

            payments = descending
                ? payments.OrderByDescending(x => x.PaymentDate).ToList()
                : payments.OrderBy(x => x.PaymentDate).ToList();
            int totalCount = payments.Count;

            return new PaginatedPaymentResponseDto
            {
                Payments = payments.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private PaymentResponseDto ToResponseDto(Payment payment)
        {
            return new PaymentResponseDto
            {
                PaymentId = payment.PaymentId,
                StudentId = payment.StudentId,
                ParentId = payment.ParentId,
                Amount = payment.Amount,
                PaymentDate = payment.PaymentDate,
                PaymentType = payment.PaymentType,
                Method = payment.Method
            };
        }
    }
}
