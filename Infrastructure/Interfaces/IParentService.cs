using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IParentService
    {
        List<ParentResponseDto> GetAllParents();
        ParentResponseDto? GetParentById(int id);
        ParentResponseDto AddParent(ParentCreateDto parentDto);
        ParentResponseDto? UpdateParent(int id, ParentCreateDto parentDto);
        int DeleteParent(int id);
        PaginatedParentResponseDto SearchParents(
            string? search,
            int? personId,
            int page,
            int pageSize,
            bool descending);
    }
}
