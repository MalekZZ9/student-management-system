using Core.DTOs;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace School_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student,Manager")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _service;

        public PaymentsController(IPaymentService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<PaymentResponseDto>> GetAllPayments() =>
            Ok(_service.GetAllPayments());

        [HttpGet("GetById/{id}")]
        public ActionResult<PaymentResponseDto> GetPaymentById(int id)
        {
            PaymentResponseDto? payment = _service.GetPaymentById(id);
            return payment == null ? NotFound() : Ok(payment);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<PaymentResponseDto> AddPayment(PaymentCreateDto dto)
        {
            PaymentResponseDto payment = _service.AddPayment(dto);
            return CreatedAtAction(
                nameof(GetPaymentById),
                new { id = payment.PaymentId },
                payment);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<PaymentResponseDto> UpdatePayment(int id, PaymentCreateDto dto)
        {
            PaymentResponseDto? payment = _service.UpdatePayment(id, dto);
            return payment == null ? NotFound() : Ok(payment);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeletePayment(int id)
        {
            int rows = _service.DeletePayment(id);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedPaymentResponseDto> SearchPayments(
            int? studentId = null, int? parentId = null, string? paymentType = null,
            int page = 1, int pageSize = 10, bool descending = false)
        {
            return Ok(_service.SearchPayments(
                studentId, parentId, paymentType, page, pageSize, descending));
        }
    }
}
