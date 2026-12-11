using System;
using System.Collections.Generic;
using System.Text;

namespace Core.DTOs
{
    public class PaginatedStudentResponseDto
    {
        public List<StudentResponseDto> Students { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
