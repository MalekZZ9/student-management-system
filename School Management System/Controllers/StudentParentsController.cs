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
    public class StudentParentsController : ControllerBase
    {
        private readonly IStudentParentService _service;

        public StudentParentsController(IStudentParentService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<StudentParentResponseDto>> GetAllRelationships() =>
            Ok(_service.GetAllRelationships());

        [HttpGet("GetById/{studentId}/{parentId}")]
        public ActionResult<StudentParentResponseDto> GetRelationship(
            int studentId, int parentId)
        {
            StudentParentResponseDto? item = _service.GetRelationship(studentId, parentId);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<StudentParentResponseDto> AddRelationship(
            StudentParentCreateDto dto)
        {
            StudentParentResponseDto item = _service.AddRelationship(dto);
            return CreatedAtAction(
                nameof(GetRelationship),
                new { studentId = item.StudentId, parentId = item.ParentId },
                item);
        }

        [HttpPut("Update/{studentId}/{parentId}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<StudentParentResponseDto> UpdateRelationship(
            int studentId, int parentId, StudentParentCreateDto dto)
        {
            StudentParentResponseDto? item =
                _service.UpdateRelationship(studentId, parentId, dto);
            return item == null ? NotFound() : Ok(item);
        }

        [HttpDelete("Delete/{studentId}/{parentId}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteRelationship(int studentId, int parentId)
        {
            int rows = _service.DeleteRelationship(studentId, parentId);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedStudentParentResponseDto> SearchRelationships(
            int? studentId = null, int? parentId = null,
            int page = 1, int pageSize = 10, bool descending = false)
        {
            return Ok(_service.SearchRelationships(
                studentId, parentId, page, pageSize, descending));
        }
    }
}
