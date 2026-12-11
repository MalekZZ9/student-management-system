using System;

namespace Core.DTOs
{
    public class SchoolResponseDto
    {
        public int SchoolId { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string Phone { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateOnly EstablishedDate { get; set; }
    }
}
