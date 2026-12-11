using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Services
{
    public class ClassSubjectService : IClassSubjectService
    {
        private readonly IGenericRepository<ClassSubject> _repository;
        private readonly ILogger<ClassSubjectService> _logger;

        public ClassSubjectService(
            IGenericRepository<ClassSubject> repository,
            ILogger<ClassSubjectService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<ClassSubjectResponseDto> GetAllClassSubjects() =>
            _repository.GetAll().Select(ToResponseDto).ToList();

        public ClassSubjectResponseDto? GetClassSubjectById(int id)
        {
            ClassSubject? item = _repository.GetById(id);
            return item == null ? null : ToResponseDto(item);
        }

        public ClassSubjectResponseDto AddClassSubject(ClassSubjectCreateDto dto)
        {
            ClassSubject item = new ClassSubject
            {
                ClassId = dto.ClassId,
                SubjectId = dto.SubjectId,
                TeacherId = dto.TeacherId
            };

            _repository.Add(item);
            _logger.LogInformation(
                "Assigned subject {SubjectId} to class {ClassId}",
                dto.SubjectId, dto.ClassId);
            return ToResponseDto(item);
        }

        public ClassSubjectResponseDto? UpdateClassSubject(
            int id, ClassSubjectCreateDto dto)
        {
            ClassSubject? item = _repository.GetById(id);
            if (item == null) return null;

            item.ClassId = dto.ClassId;
            item.SubjectId = dto.SubjectId;
            item.TeacherId = dto.TeacherId;
            _repository.Update(item);
            _logger.LogInformation("Updated class subject {ClassSubjectId}", id);
            return ToResponseDto(item);
        }

        public int DeleteClassSubject(int id)
        {
            ClassSubject? item = _repository.GetById(id);
            if (item == null) return 0;

            int rows = _repository.Delete(item);
            _logger.LogInformation("Deleted class subject {ClassSubjectId}", id);
            return rows;
        }

        public PaginatedClassSubjectResponseDto SearchClassSubjects(
            int? classId, int? subjectId, int? teacherId,
            int page, int pageSize, bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<ClassSubject> items = _repository.GetAll();

            if (classId.HasValue)
                items = items.Where(x => x.ClassId == classId.Value).ToList();
            if (subjectId.HasValue)
                items = items.Where(x => x.SubjectId == subjectId.Value).ToList();
            if (teacherId.HasValue)
                items = items.Where(x => x.TeacherId == teacherId.Value).ToList();

            items = descending
                ? items.OrderByDescending(x => x.ClassId).ToList()
                : items.OrderBy(x => x.ClassId).ToList();
            int totalCount = items.Count;

            return new PaginatedClassSubjectResponseDto
            {
                ClassSubjects = items.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private ClassSubjectResponseDto ToResponseDto(ClassSubject item)
        {
            return new ClassSubjectResponseDto
            {
                ClassSubjectId = item.ClassSubjectId,
                ClassId = item.ClassId,
                SubjectId = item.SubjectId,
                TeacherId = item.TeacherId
            };
        }
    }
}
