using DepartmentUnitService.Models;

namespace DepartmentUnitService.Services.Interfaces
{
    public interface IDepartmentUnitService
    {
        Task<List<DepartmentUnitResponse>> GetAllAsync();
        Task<DepartmentUnitResponse?> GetByIdAsync(int id);
        Task AddAsync(DepartmentUnitRequest request);
        Task UpdateAsync(int id, DepartmentUnitRequest request);
        Task DeleteAsync(int id);
    }
}
