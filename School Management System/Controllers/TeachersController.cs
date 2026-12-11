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
    public class TeachersController : ControllerBase
    {
        private readonly ITeacherService _service;

        public TeachersController(ITeacherService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<TeacherResponseDto>> GetAllTeachers() =>
            Ok(_service.GetAllTeachers());

        [HttpGet("GetById/{id}")]
        public ActionResult<TeacherResponseDto> GetTeacherById(int id)
        {
            TeacherResponseDto? teacher = _service.GetTeacherById(id);
            return teacher == null ? NotFound() : Ok(teacher);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<TeacherResponseDto> AddTeacher(TeacherCreateDto dto)
        {
            TeacherResponseDto teacher = _service.AddTeacher(dto);
            return CreatedAtAction(
                nameof(GetTeacherById),
                new { id = teacher.TeacherId },
                teacher);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<TeacherResponseDto> UpdateTeacher(
            int id,
            TeacherCreateDto dto)
        {
            TeacherResponseDto? teacher = _service.UpdateTeacher(id, dto);
            return teacher == null ? NotFound() : Ok(teacher);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteTeacher(int id)
        {
            int rows = _service.DeleteTeacher(id);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedTeacherResponseDto> SearchTeachers(
            string? search = null,
            int? schoolId = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_service.SearchTeachers(
                search,
                schoolId,
                page,
                pageSize,
                descending));
        }
    }
}
