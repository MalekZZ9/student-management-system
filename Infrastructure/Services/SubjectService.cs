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
    public class SubjectService : ISubjectService
    {
        private readonly IGenericRepository<Subject> _subjectRepository;
        private readonly ILogger<SubjectService> _logger;

        public SubjectService(
            IGenericRepository<Subject> subjectRepository,
            ILogger<SubjectService> logger)
        {
            _subjectRepository = subjectRepository;
            _logger = logger;
        }

        public List<SubjectResponseDto> GetAllSubjects()
        {
            return _subjectRepository.GetAll().Select(ToResponseDto).ToList();
        }

        public SubjectResponseDto? GetSubjectById(int id)
        {
            Subject? subject = _subjectRepository.GetById(id);
            return subject == null ? null : ToResponseDto(subject);
        }

        public SubjectResponseDto AddSubject(SubjectCreateDto subjectDto)
        {
            Subject subject = new Subject
            {
                Name = subjectDto.Name,
                Description = subjectDto.Description
            };

            _subjectRepository.Add(subject);
            _logger.LogInformation("Created subject {SubjectId}", subject.SubjectId);
            return ToResponseDto(subject);
        }

        public SubjectResponseDto? UpdateSubject(int id, SubjectCreateDto subjectDto)
        {
            Subject? subject = _subjectRepository.GetById(id);

            if (subject == null)
            {
                return null;
            }

            subject.Name = subjectDto.Name;
            subject.Description = subjectDto.Description;

            _subjectRepository.Update(subject);
            _logger.LogInformation("Updated subject {SubjectId}", id);
            return ToResponseDto(subject);
        }

        public int DeleteSubject(int id)
        {
            Subject? subject = _subjectRepository.GetById(id);

            if (subject == null)
            {
                return 0;
            }

            int deletedRows = _subjectRepository.Delete(subject);
            _logger.LogInformation("Deleted subject {SubjectId}", id);
            return deletedRows;
        }

        public PaginatedSubjectResponseDto SearchSubjects(
            string? search,
            string? exactName,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            List<Subject> subjects = _subjectRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                subjects = subjects
                    .Where(subject =>
                        subject.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        subject.Description.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (!string.IsNullOrWhiteSpace(exactName))
            {
                subjects = subjects
                    .Where(subject => string.Equals(
                        subject.Name,
                        exactName,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            subjects = descending
                ? subjects.OrderByDescending(subject => subject.Name).ToList()
                : subjects.OrderBy(subject => subject.Name).ToList();

            int totalCount = subjects.Count;

            return new PaginatedSubjectResponseDto
            {
                Subjects = subjects
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(ToResponseDto)
                    .ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private SubjectResponseDto ToResponseDto(Subject subject)
        {
            return new SubjectResponseDto
            {
                SubjectId = subject.SubjectId,
                Name = subject.Name,
                Description = subject.Description
            };
        }
    }
}
