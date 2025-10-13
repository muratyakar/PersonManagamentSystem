using ManagerUnitService.DTOs;

namespace ManagerUnitService.Services.Interfaces
{
    public interface IManagerUnitService
    {
        Task<List<ManagerUnitDto>> GetAllAsync();
        Task<ManagerUnitDto?> GetByIdAsync(int id);
        Task AddAsync(ManagerUnitCreateDto dto);
        Task UpdateAsync(int id, ManagerUnitCreateDto dto);
        Task DeleteAsync(int id);
    }
}
