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
    public class SchoolsController : ControllerBase
    {
        private readonly ISchoolService _schoolService;

        public SchoolsController(ISchoolService schoolService)
        {
            _schoolService = schoolService;
        }

        [HttpGet("Get")]
        public ActionResult<List<SchoolResponseDto>> GetAllSchools()
        {
            return Ok(_schoolService.GetAllSchools());
        }

        [HttpGet("GetById/{id}")]
        public ActionResult<SchoolResponseDto> GetSchoolById(int id)
        {
            SchoolResponseDto? school = _schoolService.GetSchoolById(id);
            return school == null ? NotFound() : Ok(school);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<SchoolResponseDto> AddSchool(SchoolCreateDto schoolDto)
        {
            SchoolResponseDto school = _schoolService.AddSchool(schoolDto);

            return CreatedAtAction(
                nameof(GetSchoolById),
                new { id = school.SchoolId },
                school);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<SchoolResponseDto> UpdateSchool(
            int id,
            SchoolCreateDto schoolDto)
        {
            SchoolResponseDto? school = _schoolService.UpdateSchool(id, schoolDto);
            return school == null ? NotFound() : Ok(school);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteSchool(int id)
        {
            int deletedRows = _schoolService.DeleteSchool(id);
            return deletedRows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedSchoolResponseDto> SearchSchools(
            string? search = null,
            int? establishedYear = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_schoolService.SearchSchools(
                search,
                establishedYear,
                page,
                pageSize,
                descending));
        }
    }
}
