namespace Core.DTOs
{
    public class ClassResponseDto
    {
        public int ClassId { get; set; }
        public int SchoolId { get; set; }
        public int GradeLevel { get; set; }
        public string Section { get; set; } = string.Empty;
        public string AcademicYear { get; set; } = string.Empty;
    }
}
