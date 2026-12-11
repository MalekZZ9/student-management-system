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
    public class ParentService : IParentService
    {
        private readonly IGenericRepository<Parent> _repository;
        private readonly ILogger<ParentService> _logger;

        public ParentService(
            IGenericRepository<Parent> repository,
            ILogger<ParentService> logger)
        {
            _repository = repository;
            _logger = logger;
        }

        public List<ParentResponseDto> GetAllParents()
        {
            return _repository.GetAll().Select(ToResponseDto).ToList();
        }

        public ParentResponseDto? GetParentById(int id)
        {
            Parent? parent = _repository.GetById(id);
            return parent == null ? null : ToResponseDto(parent);
        }

        public ParentResponseDto AddParent(ParentCreateDto dto)
        {
            Parent parent = new Parent
            {
                PersonId = dto.PersonId,
                Occupation = dto.Occupation
            };

            _repository.Add(parent);
            _logger.LogInformation("Created parent {ParentId}", parent.ParentId);
            return ToResponseDto(parent);
        }

        public ParentResponseDto? UpdateParent(int id, ParentCreateDto dto)
        {
            Parent? parent = _repository.GetById(id);
            if (parent == null) return null;

            parent.PersonId = dto.PersonId;
            parent.Occupation = dto.Occupation;
            _repository.Update(parent);
            _logger.LogInformation("Updated parent {ParentId}", id);
            return ToResponseDto(parent);
        }

        public int DeleteParent(int id)
        {
            Parent? parent = _repository.GetById(id);
            if (parent == null) return 0;

            int deletedRows = _repository.Delete(parent);
            _logger.LogInformation("Deleted parent {ParentId}", id);
            return deletedRows;
        }

        public PaginatedParentResponseDto SearchParents(
            string? search,
            int? personId,
            int page,
            int pageSize,
            bool descending)
        {
            page = page < 1 ? 1 : page;
            pageSize = pageSize < 1 ? 10 : pageSize;
            List<Parent> parents = _repository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                parents = parents
                    .Where(parent => parent.Occupation.Contains(
                        search,
                        StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (personId.HasValue)
            {
                parents = parents
                    .Where(parent => parent.PersonId == personId.Value)
                    .ToList();
            }

            parents = descending
                ? parents.OrderByDescending(parent => parent.ParentId).ToList()
                : parents.OrderBy(parent => parent.ParentId).ToList();

            int totalCount = parents.Count;
            return new PaginatedParentResponseDto
            {
                Parents = parents.Skip((page - 1) * pageSize)
                    .Take(pageSize).Select(ToResponseDto).ToList(),
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };
        }

        private ParentResponseDto ToResponseDto(Parent parent)
        {
            return new ParentResponseDto
            {
                ParentId = parent.ParentId,
                PersonId = parent.PersonId,
                Occupation = parent.Occupation
            };
        }
    }
}
