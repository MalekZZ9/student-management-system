using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IExamService
    {
        List<ExamResponseDto> GetAllExams();
        ExamResponseDto? GetExamById(int id);
        ExamResponseDto AddExam(ExamCreateDto dto);
        ExamResponseDto? UpdateExam(int id, ExamCreateDto dto);
        int DeleteExam(int id);
        PaginatedExamResponseDto SearchExams(
            string? search,
            int? classSubjectId,
            int page,
            int pageSize,
            bool descending);
    }
}
