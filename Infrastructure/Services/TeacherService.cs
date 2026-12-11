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
    public class TeacherService : ITeacherService
    {
        private readonly IGenericRepository<Teacher> _repository;
        private readonly ILogger<TeacherService> _logger;

        public TeacherService(
            IGenericRepository<Teacher> repository,
            ILogger<TeacherService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<TeacherResponseDto> GetAllTeachers()
        {
            return _repository.GetAll().Select(ToResponseDto).ToList();
        }

        public TeacherResponseDto? GetTeacherById(int id)
        {
            Teacher? teacher = _repository.GetById(id);
            return teacher == null ? null : ToResponseDto(teacher);
        }

        public TeacherResponseDto AddTeacher(TeacherCreateDto dto)
        {
            Teacher teacher = new Teacher
            {
                PersonId = dto.PersonId,
                SchoolId = dto.SchoolId,
                Specialization = dto.Specialization,
                HireDate = dto.HireDate,
                Salary = dto.Salary
            };

            _repository.Add(teacher);
            _logger.LogInformation("Created teacher {TeacherId}", teacher.TeacherId);
            return ToResponseDto(teacher);
        }

        public TeacherResponseDto? UpdateTeacher(int id, TeacherCreateDto dto)
        {
            Teacher? teacher = _repository.GetById(id);

            if (teacher == null)
            {
                return null;
            }

            teacher.PersonId = dto.PersonId;
            teacher.SchoolId = dto.SchoolId;
            teacher.Specialization = dto.Specialization;
            teacher.HireDate = dto.HireDate;
            teacher.Salary = dto.Salary;

            _repository.Update(teacher);
            _logger.LogInformation("Updated teacher {TeacherId}", id);
            return ToResponseDto(teacher);
        }

        public int DeleteTeacher(int id)
        {
            Teacher? teacher = _repository.GetById(id);
            if (teacher == null) return 0;

            int deletedRows = _repository.Delete(teacher);
            _logger.LogInformation("Deleted teacher {TeacherId}", id);
            return deletedRows;
        }

        public PaginatedTeacherResponseDto SearchTeachers(
            string? search,
            int? schoolId,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<Teacher> teachers = _repository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                teachers = teachers
                    .Where(teacher => teacher.Specialization.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (schoolId.HasValue)
            {
                teachers = teachers
                    .Where(teacher => teacher.SchoolId == schoolId.Value)
                    .ToList();
            }

            teachers = descending
                ? teachers.OrderByDescending(teacher => teacher.HireDate).ToList()
                : teachers.OrderBy(teacher => teacher.HireDate).ToList();

            int totalCount = teachers.Count;
            return new PaginatedTeacherResponseDto
            {
                Teachers = teachers.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private TeacherResponseDto ToResponseDto(Teacher teacher)
        {
            return new TeacherResponseDto
            {
                TeacherId = teacher.TeacherId,
                PersonId = teacher.PersonId,
                SchoolId = teacher.SchoolId,
                Specialization = teacher.Specialization,
                HireDate = teacher.HireDate,
                Salary = teacher.Salary
            };
        }
    }
}
