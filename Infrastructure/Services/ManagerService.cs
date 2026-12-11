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
    public class ManagerService : IManagerService
    {
        private readonly IGenericRepository<Manager> _repository;
        private readonly ILogger<ManagerService> _logger;

        public ManagerService(
            IGenericRepository<Manager> repository,
            ILogger<ManagerService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<ManagerResponseDto> GetAllManagers()
        {
            return _repository.GetAll().Select(ToResponseDto).ToList();
        }

        public ManagerResponseDto? GetManagerById(int id)
        {
            Manager? manager = _repository.GetById(id);
            return manager == null ? null : ToResponseDto(manager);
        }

        public ManagerResponseDto AddManager(ManagerCreateDto dto)
        {
            Manager manager = new Manager
            {
                PersonId = dto.PersonId,
                SchoolId = dto.SchoolId,
                HireDate = dto.HireDate,
                Salary = dto.Salary
            };

            _repository.Add(manager);
            _logger.LogInformation("Created manager {ManagerId}", manager.ManagerId);
            return ToResponseDto(manager);
        }

        public ManagerResponseDto? UpdateManager(int id, ManagerCreateDto dto)
        {
            Manager? manager = _repository.GetById(id);
            if (manager == null) return null;

            manager.PersonId = dto.PersonId;
            manager.SchoolId = dto.SchoolId;
            manager.HireDate = dto.HireDate;
            manager.Salary = dto.Salary;
            _repository.Update(manager);
            _logger.LogInformation("Updated manager {ManagerId}", id);
            return ToResponseDto(manager);
        }

        public int DeleteManager(int id)
        {
            Manager? manager = _repository.GetById(id);
            if (manager == null) return 0;

            int deletedRows = _repository.Delete(manager);
            _logger.LogInformation("Deleted manager {ManagerId}", id);
            return deletedRows;
        }

        public PaginatedManagerResponseDto SearchManagers(
            string? search,
            int? schoolId,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<Manager> managers = _repository.GetAll();

            if (int.TryParse(search, out int id))
            {
                managers = managers
                    .Where(manager =>
                        manager.ManagerId == id || manager.PersonId == id)
                    .ToList();
            }

            if (schoolId.HasValue)
            {
                managers = managers
                    .Where(manager => manager.SchoolId == schoolId.Value)
                    .ToList();
            }

            managers = descending
                ? managers.OrderByDescending(manager => manager.HireDate).ToList()
                : managers.OrderBy(manager => manager.HireDate).ToList();

            int totalCount = managers.Count;
            return new PaginatedManagerResponseDto
            {
                Managers = managers.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private ManagerResponseDto ToResponseDto(Manager manager)
        {
            return new ManagerResponseDto
            {
                ManagerId = manager.ManagerId,
                PersonId = manager.PersonId,
                SchoolId = manager.SchoolId,
                HireDate = manager.HireDate,
                Salary = manager.Salary
            };
        }
    }
}
