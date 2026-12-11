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
    public class SubjectsController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectsController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [HttpGet("Get")]
        public ActionResult<List<SubjectResponseDto>> GetAllSubjects()
        {
            return Ok(_subjectService.GetAllSubjects());
        }

        [HttpGet("GetById/{id}")]
        public ActionResult<SubjectResponseDto> GetSubjectById(int id)
        {
            SubjectResponseDto? subject = _subjectService.GetSubjectById(id);
            return subject == null ? NotFound() : Ok(subject);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<SubjectResponseDto> AddSubject(
            SubjectCreateDto subjectDto)
        {
            SubjectResponseDto subject = _subjectService.AddSubject(subjectDto);
            return CreatedAtAction(
                nameof(GetSubjectById),
                new { id = subject.SubjectId },
                subject);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<SubjectResponseDto> UpdateSubject(
            int id,
            SubjectCreateDto subjectDto)
        {
            SubjectResponseDto? subject =
                _subjectService.UpdateSubject(id, subjectDto);
            return subject == null ? NotFound() : Ok(subject);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteSubject(int id)
        {
            int deletedRows = _subjectService.DeleteSubject(id);
            return deletedRows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedSubjectResponseDto> SearchSubjects(
            string? search = null,
            string? exactName = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_subjectService.SearchSubjects(
                search,
                exactName,
                page,
                pageSize,
                descending));
        }
    }
}
