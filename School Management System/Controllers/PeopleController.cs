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
    public class PeopleController : ControllerBase
    {
        private readonly IPersonService _personService;

        public PeopleController(IPersonService personService)
        {
            _personService = personService;
        }

        [HttpGet("Get")]
        public ActionResult<List<PersonResponseDto>> GetAllPeople()
        {
            return Ok(_personService.GetAllPeople());
        }

        [HttpGet("GetById/{id}")]
        public ActionResult<PersonResponseDto> GetPersonById(int id)
        {
            PersonResponseDto? person = _personService.GetPersonById(id);
            return person == null ? NotFound() : Ok(person);
        }

        [HttpPost("Add")]
        [Authorize(Roles = "Manager")]
        public ActionResult<PersonResponseDto> AddPerson(PersonCreateDto personDto)
        {
            PersonResponseDto person = _personService.AddPerson(personDto);
            return CreatedAtAction(
                nameof(GetPersonById),
                new { id = person.PersonId },
                person);
        }

        [HttpPut("Update/{id}")]
        [Authorize(Roles = "Manager")]
        public ActionResult<PersonResponseDto> UpdatePerson(
            int id,
            PersonCreateDto personDto)
        {
            PersonResponseDto? person = _personService.UpdatePerson(id, personDto);
            return person == null ? NotFound() : Ok(person);
        }

        [HttpDelete("Delete/{id}")]
        [Authorize(Roles = "Manager")]
        public IActionResult DeletePerson(int id)
        {
            int deletedRows = _personService.DeletePerson(id);
            return deletedRows == 0 ? NotFound() : NoContent();
        }

        [HttpGet("Search")]
        public ActionResult<PaginatedPersonResponseDto> SearchPeople(
            string? search = null,
            string? gender = null,
            int page = 1,
            int pageSize = 10,
            bool descending = false)
        {
            return Ok(_personService.SearchPeople(
                search,
                gender,
                page,
                pageSize,
                descending));
        }
    }
}
