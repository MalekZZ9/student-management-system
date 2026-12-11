using System.Collections.Generic;

namespace Core.DTOs
{
    public class PaginatedStudentParentResponseDto
    {
        public List<StudentParentResponseDto> Relationships { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
