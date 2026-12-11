using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Services
{
    public class ExamService : IExamService
    {
        private readonly IGenericRepository<Exam> _repository;
        private readonly ILogger<ExamService> _logger;

        public ExamService(
            IGenericRepository<Exam> repository,
            ILogger<ExamService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<ExamResponseDto> GetAllExams() =>
            _repository.GetAll().Select(ToResponseDto).ToList();

        public ExamResponseDto? GetExamById(int id)
        {
            Exam? exam = _repository.GetById(id);
            return exam == null ? null : ToResponseDto(exam);
        }

        public ExamResponseDto AddExam(ExamCreateDto dto)
        {
            Exam exam = new Exam
            {
                ClassSubjectId = dto.ClassSubjectId,
                Title = dto.Title,
                ExamType = dto.ExamType,
                ExamDate = dto.ExamDate,
                MaxScore = dto.MaxScore
            };

            _repository.Add(exam);
            _logger.LogInformation("Created exam {ExamId}", exam.ExamId);
            return ToResponseDto(exam);
        }

        public ExamResponseDto? UpdateExam(int id, ExamCreateDto dto)
        {
            Exam? exam = _repository.GetById(id);
            if (exam == null) return null;

            exam.ClassSubjectId = dto.ClassSubjectId;
            exam.Title = dto.Title;
            exam.ExamType = dto.ExamType;
            exam.ExamDate = dto.ExamDate;
            exam.MaxScore = dto.MaxScore;
            _repository.Update(exam);
            _logger.LogInformation("Updated exam {ExamId}", id);
            return ToResponseDto(exam);
        }

        public int DeleteExam(int id)
        {
            Exam? exam = _repository.GetById(id);
            if (exam == null) return 0;

            int deletedRows = _repository.Delete(exam);
            _logger.LogInformation("Deleted exam {ExamId}", id);
            return deletedRows;
        }

        public PaginatedExamResponseDto SearchExams(
            string? search,
            int? classSubjectId,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<Exam> exams = _repository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                exams = exams
                    .Where(exam =>
                        exam.Title.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        exam.ExamType.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (classSubjectId.HasValue)
            {
                exams = exams
                    .Where(exam => exam.ClassSubjectId == classSubjectId.Value)
                    .ToList();
            }

            exams = descending
                ? exams.OrderByDescending(exam => exam.ExamDate).ToList()
                : exams.OrderBy(exam => exam.ExamDate).ToList();

            int totalCount = exams.Count;
            return new PaginatedExamResponseDto
            {
                Exams = exams.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private ExamResponseDto ToResponseDto(Exam exam)
        {
            return new ExamResponseDto
            {
                ExamId = exam.ExamId,
                ClassSubjectId = exam.ClassSubjectId,
                Title = exam.Title,
                ExamType = exam.ExamType,
                ExamDate = exam.ExamDate,
                MaxScore = exam.MaxScore
            };
        }
    }
}
