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
    public class ExamsController : ControllerBase
    {
        private readonly IExamService _service;

        public ExamsController(IExamService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<ExamResponseDto>> GetAllExams() =>
            Ok(_service.GetAllExams());

        [HttpGet("GetById/{id}")]
        public ActionResult<ExamResponseDto> GetExamById(int id)
        {
            ExamResponseDto? exam = _service.GetExamById(id);
            return exam == null ? NotFound() : Ok(exam);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ExamResponseDto> AddExam(ExamCreateDto dto)
        {
            ExamResponseDto exam = _service.AddExam(dto);
            return CreatedAtAction(nameof(GetExamById), new { id = exam.ExamId }, exam);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ExamResponseDto> UpdateExam(int id, ExamCreateDto dto)
        {
            ExamResponseDto? exam = _service.UpdateExam(id, dto);
            return exam == null ? NotFound() : Ok(exam);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteExam(int id)
        {
            int rows = _service.DeleteExam(id);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedExamResponseDto> SearchExams(
            string? search = null,
            int? classSubjectId = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_service.SearchExams(
                search,
                classSubjectId,
                page,
                pageSize,
                descending));
        }
    }
}
