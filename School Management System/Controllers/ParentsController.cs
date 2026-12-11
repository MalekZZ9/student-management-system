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
    public class ParentsController : ControllerBase
    {
        private readonly IParentService _service;

        public ParentsController(IParentService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<ParentResponseDto>> GetAllParents() =>
            Ok(_service.GetAllParents());

        [HttpGet("GetById/{id}")]
        public ActionResult<ParentResponseDto> GetParentById(int id)
        {
            ParentResponseDto? parent = _service.GetParentById(id);
            return parent == null ? NotFound() : Ok(parent);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ParentResponseDto> AddParent(ParentCreateDto dto)
        {
            ParentResponseDto parent = _service.AddParent(dto);
            return CreatedAtAction(
                nameof(GetParentById),
                new { id = parent.ParentId },
                parent);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<ParentResponseDto> UpdateParent(
            int id,
            ParentCreateDto dto)
        {
            ParentResponseDto? parent = _service.UpdateParent(id, dto);
            return parent == null ? NotFound() : Ok(parent);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeleteParent(int id)
        {
            int rows = _service.DeleteParent(id);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedParentResponseDto> SearchParents(
            string? search = null,
            int? personId = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_service.SearchParents(
                search,
                personId,
                page,
                pageSize,
                descending));
        }
    }
}
