using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface ISchoolService
    {
        List<SchoolResponseDto> GetAllSchools();
        SchoolResponseDto? GetSchoolById(int id);
        SchoolResponseDto AddSchool(SchoolCreateDto schoolDto);
        SchoolResponseDto? UpdateSchool(int id, SchoolCreateDto schoolDto);
        int DeleteSchool(int id);
        PaginatedSchoolResponseDto SearchSchools(
            string? search,
            int? establishedYear,
            int page,
            int pageSize,
            bool descending);
    }
}
