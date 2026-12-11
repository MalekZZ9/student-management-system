using System.Collections.Generic;

namespace Core.DTOs
{
    public class PaginatedPersonResponseDto
    {
        public List<PersonResponseDto> People { get; set; } = new();
        public int TotalCount { get; set; }
        public int Page { get; set; }
        public int PageSize { get; set; }
    }
}
