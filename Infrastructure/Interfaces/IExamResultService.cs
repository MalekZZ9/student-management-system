using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IExamResultService
    {
        List<ExamResultResponseDto> GetAllResults();
        ExamResultResponseDto? GetResult(int examId, int studentId);
        ExamResultResponseDto AddResult(ExamResultCreateDto dto);
        ExamResultResponseDto? UpdateResult(int examId, int studentId, ExamResultCreateDto dto);
        int DeleteResult(int examId, int studentId);
        PaginatedExamResultResponseDto SearchResults(
            int? examId,
            int? studentId,
            int page,
            int pageSize,
            bool descending);
    }
}
