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
    public class SchoolService : ISchoolService
    {
        private readonly IGenericRepository<School> _schoolRepository;
        private readonly ILogger<SchoolService> _logger;

        public SchoolService(
            IGenericRepository<School> schoolRepository,
            ILogger<SchoolService> logger)
        {
            _schoolRepository = schoolRepository;
            _logger = logger;
        }

        public List<SchoolResponseDto> GetAllSchools()
        {
            return _schoolRepository.GetAll()
                .Select(ToResponseDto)
                .ToList();
        }

        public SchoolResponseDto? GetSchoolById(int id)
        {
            School? school = _schoolRepository.GetById(id);
            return school == null ? null : ToResponseDto(school);
        }

        public SchoolResponseDto AddSchool(SchoolCreateDto schoolDto)
        {
            School school = new School
            {
                Name = schoolDto.Name,
                Address = schoolDto.Address,
                Phone = schoolDto.Phone,
                Email = schoolDto.Email,
                EstablishedDate = schoolDto.EstablishedDate
            };

            _schoolRepository.Add(school);
            _logger.LogInformation("Created school {SchoolId}", school.SchoolId);

            return ToResponseDto(school);
        }

        public SchoolResponseDto? UpdateSchool(int id, SchoolCreateDto schoolDto)
        {
            School? school = _schoolRepository.GetById(id);

            if (school == null)
            {
                return null;
            }

            school.Name = schoolDto.Name;
            school.Address = schoolDto.Address;
            school.Phone = schoolDto.Phone;
            school.Email = schoolDto.Email;
            school.EstablishedDate = schoolDto.EstablishedDate;

            _schoolRepository.Update(school);
            _logger.LogInformation("Updated school {SchoolId}", school.SchoolId);

            return ToResponseDto(school);
        }

        public int DeleteSchool(int id)
        {
            School? school = _schoolRepository.GetById(id);

            if (school == null)
            {
                return 0;
            }

            int deletedRows = _schoolRepository.Delete(school);
            _logger.LogInformation("Deleted school {SchoolId}", id);
            return deletedRows;
        }

        public PaginatedSchoolResponseDto SearchSchools(
            string? search,
            int? establishedYear,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;

            List<School> schools = _schoolRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                schools = schools
                    .Where(school =>
                        school.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                        school.Address.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (establishedYear.HasValue)
            {
                schools = schools
                    .Where(school => school.EstablishedDate.Year == establishedYear.Value)
                    .ToList();
            }

            schools = descending
                ? schools.OrderByDescending(school => school.Name).ToList()
                : schools.OrderBy(school => school.Name).ToList();

            int totalCount = schools.Count;

            return new PaginatedSchoolResponseDto
            {
                Schools = schools
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(ToResponseDto)
                    .ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private SchoolResponseDto ToResponseDto(School school)
        {
            return new SchoolResponseDto
            {
                SchoolId = school.SchoolId,
                Name = school.Name,
                Address = school.Address,
                Phone = school.Phone,
                Email = school.Email,
                EstablishedDate = school.EstablishedDate
            };
        }
    }
}
