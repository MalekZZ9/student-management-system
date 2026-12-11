using Core.DTOs;
using Core.Models;
using DataAccess.Interfaces;
using Infrastructure.Interfaces;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;

namespace Infrastructure.Services
{
    public class StudentParentService : IStudentParentService
    {
        private readonly IGenericRepository<StudentParent> _repository;
        private readonly ILogger<StudentParentService> _logger;

        public StudentParentService(
            IGenericRepository<StudentParent> repository,
            ILogger<StudentParentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<StudentParentResponseDto> GetAllRelationships() =>
            _repository.GetAll().Select(ToResponseDto).ToList();

        public StudentParentResponseDto? GetRelationship(int studentId, int parentId)
        {
            StudentParent? item = _repository.GetByIds(studentId, parentId);
            return item == null ? null : ToResponseDto(item);
        }

        public StudentParentResponseDto AddRelationship(StudentParentCreateDto dto)
        {
            StudentParent item = new StudentParent
            {
                StudentId = dto.StudentId,
                ParentId = dto.ParentId,
                Relationship = dto.Relationship
            };

            _repository.Add(item);
            _logger.LogInformation(
                "Linked student {StudentId} to parent {ParentId}",
                dto.StudentId,
                dto.ParentId);
            return ToResponseDto(item);
        }

        public StudentParentResponseDto? UpdateRelationship(
            int studentId, int parentId, StudentParentCreateDto dto)
        {
            StudentParent? item = _repository.GetByIds(studentId, parentId);
            if (item == null) return null;

            item.Relationship = dto.Relationship;
            _repository.Update(item);
            _logger.LogInformation(
                "Updated student-parent relationship for {StudentId} and {ParentId}",
                studentId, parentId);
            return ToResponseDto(item);
        }

        public int DeleteRelationship(int studentId, int parentId)
        {
            StudentParent? item = _repository.GetByIds(studentId, parentId);
            if (item == null) return 0;

            int rows = _repository.Delete(item);
            _logger.LogInformation(
                "Removed student-parent relationship for {StudentId} and {ParentId}",
                studentId, parentId);
            return rows;
        }

        public PaginatedStudentParentResponseDto SearchRelationships(
            int? studentId, int? parentId, int page, int pageSize, bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<StudentParent> items = _repository.GetAll();

            if (studentId.HasValue)
                items = items.Where(x => x.StudentId == studentId.Value).ToList();
            if (parentId.HasValue)
                items = items.Where(x => x.ParentId == parentId.Value).ToList();

            items = descending
                ? items.OrderByDescending(x => x.StudentId).ToList()
                : items.OrderBy(x => x.StudentId).ToList();

            int totalCount = items.Count;
            return new PaginatedStudentParentResponseDto
            {
                Relationships = items.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private StudentParentResponseDto ToResponseDto(StudentParent item)
        {
            return new StudentParentResponseDto
            {
                StudentId = item.StudentId,
                ParentId = item.ParentId,
                Relationship = item.Relationship
            };
        }
    }
}
