namespace Core.DTOs
{
    public class ParentResponseDto
    {
        public int ParentId { get; set; }
        public int PersonId { get; set; }
        public string Occupation { get; set; } = string.Empty;
    }
}
