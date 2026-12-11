using System.Collections.Generic;

namespace Core.DTOs
{
    public class PaginatedExamResultResponseDto
    {
        public List<ExamResultResponseDto> Results { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
