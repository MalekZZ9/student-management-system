using Core.DTOs;
using Core.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Interfaces
{
    public interface IStudentService
    {
        List<StudentResponseDto> GetAllStudents();
        StudentResponseDto? GetStudentById(int id);
        StudentResponseDto AddStudent(StudentCreateDto studentDto);
        StudentResponseDto? UpdateStudent(int id, StudentCreateDto studentDto);
        int DeleteStudent(int id);
        PaginatedStudentResponseDto SearchStudents(
            string? search,
            int? classId,
            int page,
            int pageSize,
            bool descending);
    }
}
