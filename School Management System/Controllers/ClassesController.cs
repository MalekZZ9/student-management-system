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
    public class ClassesController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassesController(IClassService classService)
        {
            _classService = classService;
        }

        [HttpGet("Get")]
        public ActionResult<List<ClassResponseDto>> GetAllClasses()
        {
            return Ok(_classService.GetAllClasses());
        }

        [HttpGet("GetById/{id}")]
        public ActionResult<ClassResponseDto> GetClassById(int id)
        {
            ClassResponseDto? schoolClass = _classService.GetClassById(id);
            return schoolClass == null ? NotFound() : Ok(schoolClass);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ClassResponseDto> AddClass(ClassCreateDto classDto)
        {
            ClassResponseDto schoolClass = _classService.AddClass(classDto);
            return CreatedAtAction(
                nameof(GetClassById),
                new { id = schoolClass.ClassId },
                schoolClass);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ClassResponseDto> UpdateClass(
            int id,
            ClassCreateDto classDto)
        {
            ClassResponseDto? schoolClass =
                _classService.UpdateClass(id, classDto);
            return schoolClass == null ? NotFound() : Ok(schoolClass);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteClass(int id)
        {
            int deletedRows = _classService.DeleteClass(id);
            return deletedRows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedClassResponseDto> SearchClasses(
            string? search = null,
            int? schoolId = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_classService.SearchClasses(
                search,
                schoolId,
                page,
                pageSize,
                descending));
        }
    }
}
