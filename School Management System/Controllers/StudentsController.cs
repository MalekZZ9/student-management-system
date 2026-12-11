using Core.DTOs;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;

namespace School_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Student,Manager")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _studentService;

        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        [HttpGet("Get")]
        public ActionResult<List<StudentResponseDto>> GetAllStudents()
        {
            return Ok(_studentService.GetAllStudents());
        }

        [HttpGet("GetById/{id}")]
        public ActionResult<StudentResponseDto> GetStudentById(int id)
        {
            StudentResponseDto? student = _studentService.GetStudentById(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<StudentResponseDto> AddStudent(StudentCreateDto studentDto)
        {
            StudentResponseDto student = _studentService.AddStudent(studentDto);

            return CreatedAtAction(
                nameof(GetStudentById),
                new { id = student.StudentId },
                student);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<StudentResponseDto> UpdateStudent(
            int id,
            StudentCreateDto studentDto)
        {
            StudentResponseDto? student =
                _studentService.UpdateStudent(id, studentDto);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(student);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteStudent(int id)
        {
            int deletedRows = _studentService.DeleteStudent(id);

            if (deletedRows == 0)
            {
                return NotFound();
            }

            return NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedStudentResponseDto> SearchStudents(
            string? search = null,
            int? classId = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_studentService.SearchStudents(
                search,
                classId,
                page,
                pageSize,
                descending));
        }
    }
}
