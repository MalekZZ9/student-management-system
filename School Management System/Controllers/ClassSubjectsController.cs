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
    public class ClassSubjectsController : ControllerBase
    {
        private readonly IClassSubjectService _service;

        public ClassSubjectsController(IClassSubjectService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<ClassSubjectResponseDto>> GetAllClassSubjects() =>
            Ok(_service.GetAllClassSubjects());

        [HttpGet("GetById/{id}")]
        public ActionResult<ClassSubjectResponseDto> GetClassSubjectById(int id)
        {
            ClassSubjectResponseDto? item = _service.GetClassSubjectById(id);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ClassSubjectResponseDto> AddClassSubject(
            ClassSubjectCreateDto dto)
        {
            ClassSubjectResponseDto item = _service.AddClassSubject(dto);
            return CreatedAtAction(
                nameof(GetClassSubjectById),
                new { id = item.ClassSubjectId },
                item);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ClassSubjectResponseDto> UpdateClassSubject(
            int id, ClassSubjectCreateDto dto)
        {
            ClassSubjectResponseDto? item = _service.UpdateClassSubject(id, dto);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteClassSubject(int id)
        {
            int rows = _service.DeleteClassSubject(id);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedClassSubjectResponseDto> SearchClassSubjects(
            int? classId = null, int? subjectId = null, int? teacherId = null,
            int page = 1, int pageSize = 10, bool descending = false)
        {
            return Ok(_service.SearchClassSubjects(
                classId, subjectId, teacherId, page, pageSize, descending));
        }
    }
}
