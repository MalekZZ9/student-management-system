using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface ITeacherService
    {
        List<TeacherResponseDto> GetAllTeachers();
        TeacherResponseDto? GetTeacherById(int id);
        TeacherResponseDto AddTeacher(TeacherCreateDto teacherDto);
        TeacherResponseDto? UpdateTeacher(int id, TeacherCreateDto teacherDto);
        int DeleteTeacher(int id);
        PaginatedTeacherResponseDto SearchTeachers(
            string? search,
            int? schoolId,
            int page,
            int pageSize,
            bool descending);
    }
}
