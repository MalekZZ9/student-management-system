using System;

namespace Core.DTOs
{
    public class ExamResponseDto
    {
        public int ExamId { get; set; }
        public int ClassSubjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string ExamType { get; set; } = string.Empty;
        public DateOnly ExamDate { get; set; }
        public decimal MaxScore { get; set; }
    }
}
