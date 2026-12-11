using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IClassSubjectService
    {
        List<ClassSubjectResponseDto> GetAllClassSubjects();
        ClassSubjectResponseDto? GetClassSubjectById(int id);
        ClassSubjectResponseDto AddClassSubject(ClassSubjectCreateDto dto);
        ClassSubjectResponseDto? UpdateClassSubject(int id, ClassSubjectCreateDto dto);
        int DeleteClassSubject(int id);
        PaginatedClassSubjectResponseDto SearchClassSubjects(
            int? classId, int? subjectId, int? teacherId,
            int page, int pageSize, bool descending);
    }
}
