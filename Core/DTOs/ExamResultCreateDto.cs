using System.ComponentModel.DataAnnotations;

namespace Core.DTOs
{
    public class ExamResultCreateDto
    {
        [Range(1, int.MaxValue)]
        public int ExamId { get; set; }

        [Range(1, int.MaxValue)]
        public int StudentId { get; set; }

        [Range(typeof(decimal), "0", "100.00")]
        public decimal Score { get; set; }
    }
}
