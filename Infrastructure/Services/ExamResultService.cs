using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Services
{
    public class ExamResultService : IExamResultService
    {
        private readonly IGenericRepository<ExamResult> _repository;
        private readonly ILogger<ExamResultService> _logger;

        public ExamResultService(
            IGenericRepository<ExamResult> repository,
            ILogger<ExamResultService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<ExamResultResponseDto> GetAllResults() =>
            _repository.GetAll().Select(ToResponseDto).ToList();

        public ExamResultResponseDto? GetResult(int examId, int studentId)
        {
            ExamResult? result = _repository.GetByIds(examId, studentId);
            return result == null ? null : ToResponseDto(result);
        }

        public ExamResultResponseDto AddResult(ExamResultCreateDto dto)
        {
            ExamResult result = new ExamResult
            {
                ExamId = dto.ExamId,
                StudentId = dto.StudentId,
                Score = dto.Score
            };

            _repository.Add(result);
            _logger.LogInformation(
                "Added result for exam {ExamId} and student {StudentId}",
                result.ExamId,
                result.StudentId);
            return ToResponseDto(result);
        }

        public ExamResultResponseDto? UpdateResult(
            int examId,
            int studentId,
            ExamResultCreateDto dto)
        {
            ExamResult? result = _repository.GetByIds(examId, studentId);
            if (result == null) return null;

            result.Score = dto.Score;
            _repository.Update(result);
            _logger.LogInformation(
                "Updated result for exam {ExamId} and student {StudentId}",
                examId,
                studentId);
            return ToResponseDto(result);
        }

        public int DeleteResult(int examId, int studentId)
        {
            ExamResult? result = _repository.GetByIds(examId, studentId);
            if (result == null) return 0;

            int deletedRows = _repository.Delete(result);
            _logger.LogInformation(
                "Deleted result for exam {ExamId} and student {StudentId}",
                examId,
                studentId);
            return deletedRows;
        }

        public PaginatedExamResultResponseDto SearchResults(
            int? examId,
            int? studentId,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<ExamResult> results = _repository.GetAll();

            if (examId.HasValue)
                results = results.Where(result => result.ExamId == examId.Value).ToList();

            if (studentId.HasValue)
                results = results.Where(result => result.StudentId == studentId.Value).ToList();

            results = descending
                ? results.OrderByDescending(result => result.Score).ToList()
                : results.OrderBy(result => result.Score).ToList();

            int totalCount = results.Count;
            return new PaginatedExamResultResponseDto
            {
                Results = results.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private ExamResultResponseDto ToResponseDto(ExamResult result)
        {
            return new ExamResultResponseDto
            {
                ExamId = result.ExamId,
                StudentId = result.StudentId,
                Score = result.Score
            };
        }
    }
}
