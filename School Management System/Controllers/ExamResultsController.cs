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
    public class ExamResultsController : ControllerBase
    {
        private readonly IExamResultService _service;

        public ExamResultsController(IExamResultService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<ExamResultResponseDto>> GetAllResults() =>
            Ok(_service.GetAllResults());

        [HttpGet("GetById/{examId}/{studentId}")]
        public ActionResult<ExamResultResponseDto> GetResult(
            int examId,
            int studentId)
        {
            ExamResultResponseDto? result = _service.GetResult(examId, studentId);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ExamResultResponseDto> AddResult(ExamResultCreateDto dto)
        {
            ExamResultResponseDto result = _service.AddResult(dto);
            return CreatedAtAction(
                nameof(GetResult),
                new { examId = result.ExamId, studentId = result.StudentId },
                result);
        }

        [HttpPut("Update/{examId}/{studentId}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ExamResultResponseDto> UpdateResult(
            int examId,
            int studentId,
            ExamResultCreateDto dto)
        {
            ExamResultResponseDto? result =
                _service.UpdateResult(examId, studentId, dto);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpDelete("Delete/{examId}/{studentId}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteResult(int examId, int studentId)
        {
            int rows = _service.DeleteResult(examId, studentId);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedExamResultResponseDto> SearchResults(
            int? examId = null,
            int? studentId = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_service.SearchResults(
                examId,
                studentId,
                page,
                pageSize,
                descending));
        }
    }
}
