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
    public class ClassService : IClassService
    {
        private readonly IGenericRepository<Class> _classRepository;
        private readonly ILogger<ClassService> _logger;

        public ClassService(
            IGenericRepository<Class> classRepository,
            ILogger<ClassService> logger)
        {
            _classRepository = classRepository;
            _logger = logger;
        }

        public List<ClassResponseDto> GetAllClasses()
        {
            return _classRepository.GetAll().Select(ToResponseDto).ToList();
        }

        public ClassResponseDto? GetClassById(int id)
        {
            Class? schoolClass = _classRepository.GetById(id);
            return schoolClass == null ? null : ToResponseDto(schoolClass);
        }

        public ClassResponseDto AddClass(ClassCreateDto classDto)
        {
            Class schoolClass = new Class
            {
                SchoolId = classDto.SchoolId,
                GradeLevel = classDto.GradeLevel,
                Section = classDto.Section,
                AcademicYear = classDto.AcademicYear
            };

            _classRepository.Add(schoolClass);
            _logger.LogInformation("Created class {ClassId}", schoolClass.ClassId);
            return ToResponseDto(schoolClass);
        }

        public ClassResponseDto? UpdateClass(int id, ClassCreateDto classDto)
        {
            Class? schoolClass = _classRepository.GetById(id);

            if (schoolClass == null)
            {
                return null;
            }

            schoolClass.SchoolId = classDto.SchoolId;
            schoolClass.GradeLevel = classDto.GradeLevel;
            schoolClass.Section = classDto.Section;
            schoolClass.AcademicYear = classDto.AcademicYear;

            _classRepository.Update(schoolClass);
            _logger.LogInformation("Updated class {ClassId}", id);
            return ToResponseDto(schoolClass);
        }

        public int DeleteClass(int id)
        {
            Class? schoolClass = _classRepository.GetById(id);

            if (schoolClass == null)
            {
                return 0;
            }

            int deletedRows = _classRepository.Delete(schoolClass);
            _logger.LogInformation("Deleted class {ClassId}", id);
            return deletedRows;
        }

        public PaginatedClassResponseDto SearchClasses(
            string? search,
            int? schoolId,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            List<Class> classes = _classRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                classes = classes
                    .Where(schoolClass =>
                        schoolClass.Section.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        schoolClass.AcademicYear.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (schoolId.HasValue)
            {
                classes = classes
                    .Where(schoolClass => schoolClass.SchoolId == schoolId.Value)
                    .ToList();
            }

            classes = descending
                ? classes.OrderByDescending(schoolClass => schoolClass.GradeLevel).ToList()
                : classes.OrderBy(schoolClass => schoolClass.GradeLevel).ToList();

            int totalCount = classes.Count;

            return new PaginatedClassResponseDto
            {
                Classes = classes
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(ToResponseDto)
                    .ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private ClassResponseDto ToResponseDto(Class schoolClass)
        {
            return new ClassResponseDto
            {
                ClassId = schoolClass.ClassId,
                SchoolId = schoolClass.SchoolId,
                GradeLevel = schoolClass.GradeLevel,
                Section = schoolClass.Section,
                AcademicYear = schoolClass.AcademicYear
            };
        }
    }
}
