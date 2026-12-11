using Core.DTOs;
using System.Collections.Generic;

namespace Infrastructure.Interfaces
{
    public interface IManagerService
    {
        List<ManagerResponseDto> GetAllManagers();
        ManagerResponseDto? GetManagerById(int id);
        ManagerResponseDto AddManager(ManagerCreateDto managerDto);
        ManagerResponseDto? UpdateManager(int id, ManagerCreateDto managerDto);
        int DeleteManager(int id);
        PaginatedManagerResponseDto SearchManagers(
            string? search,
            int? schoolId,
            int page,
            int pageSize,
            bool descending);
    }
}
