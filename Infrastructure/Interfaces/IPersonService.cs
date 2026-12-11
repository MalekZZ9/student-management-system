using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IPersonService
    {
        List<PersonResponseDto> GetAllPeople();
        PersonResponseDto? GetPersonById(int id);
        PersonResponseDto AddPerson(PersonCreateDto personDto);
        PersonResponseDto? UpdatePerson(int id, PersonCreateDto personDto);
        int DeletePerson(int id);
        PaginatedPersonResponseDto SearchPeople(
            string? search,
            string? gender,
            int page,
            int pageSize,
            bool descending);
    }
}
