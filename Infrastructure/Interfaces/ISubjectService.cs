using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface ISubjectService
    {
        List<SubjectResponseDto> GetAllSubjects();
        SubjectResponseDto? GetSubjectById(int id);
        SubjectResponseDto AddSubject(SubjectCreateDto subjectDto);
        SubjectResponseDto? UpdateSubject(int id, SubjectCreateDto subjectDto);
        int DeleteSubject(int id);
        PaginatedSubjectResponseDto SearchSubjects(
            string? search,
            string? exactName,
            int page,
            int pageSize,
            bool descending);
    }
}
