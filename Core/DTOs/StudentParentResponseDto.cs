namespace Core.DTOs
{
    public class StudentParentResponseDto
    {
        public int StudentId { get; set; }
        public int ParentId { get; set; }
        public string Relationship { get; set; } = string.Empty;
    }
}
