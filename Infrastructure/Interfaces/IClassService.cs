using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IClassService
    {
        List<ClassResponseDto> GetAllClasses();
        ClassResponseDto? GetClassById(int id);
        ClassResponseDto AddClass(ClassCreateDto classDto);
        ClassResponseDto? UpdateClass(int id, ClassCreateDto classDto);
        int DeleteClass(int id);
        PaginatedClassResponseDto SearchClasses(
            string? search,
            int? schoolId,
            int page,
            int pageSize,
            bool descending);
    }
}
