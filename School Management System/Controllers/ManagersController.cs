using Core.DTOs;
using Infrastructure.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace School_Management_System.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Manager")]
    public class ManagersController : ControllerBase
    {
        private readonly IManagerService _service;

        public ManagersController(IManagerService service)
        {
            _service = service;
        }

        [HttpGet("Get")]
        public ActionResult<List<ManagerResponseDto>> GetAllManagers() =>
            Ok(_service.GetAllManagers());

        [HttpGet("GetById/{id}")]
        public ActionResult<ManagerResponseDto> GetManagerById(int id)
        {
            ManagerResponseDto? manager = _service.GetManagerById(id);
            return manager == null ? NotFound() : Ok(manager);
        }

        [HttpPost("Add")]
        public ActionResult<ManagerResponseDto> AddManager(ManagerCreateDto dto)
        {
            ManagerResponseDto manager = _service.AddManager(dto);
            return CreatedAtAction(
                nameof(GetManagerById),
                new { id = manager.ManagerId },
                manager);
        }

        [HttpPut("Update/{id}")]
        public ActionResult<ManagerResponseDto> UpdateManager(
            int id,
            ManagerCreateDto dto)
        {
            ManagerResponseDto? manager = _service.UpdateManager(id, dto);
            return manager == null ? NotFound() : Ok(manager);
        }

        [HttpDelete("Delete/{id}")]
        public IActionResult DeleteManager(int id)
        {
            int rows = _service.DeleteManager(id);
            return rows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedManagerResponseDto> SearchManagers(
            string? search = null,
            int? schoolId = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_service.SearchManagers(
                search,
                schoolId,
                page,
                pageSize,
                descending));
        }
    }
}
