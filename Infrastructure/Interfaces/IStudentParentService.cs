using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IStudentParentService
    {
        List<StudentParentResponseDto> GetAllRelationships();
        StudentParentResponseDto? GetRelationship(int studentId, int parentId);
        StudentParentResponseDto AddRelationship(StudentParentCreateDto dto);
        StudentParentResponseDto? UpdateRelationship(
            int studentId, int parentId, StudentParentCreateDto dto);
        int DeleteRelationship(int studentId, int parentId);
        PaginatedStudentParentResponseDto SearchRelationships(
            int? studentId, int? parentId, int page, int pageSize, bool descending);
    }
}
