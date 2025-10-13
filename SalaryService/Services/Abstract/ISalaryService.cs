using SalaryService.Entities;

namespace SalaryService.Services.Abstract
{
    public interface ISalaryService
    {
        Task<List<Salary>> GetAllAsync();
        Task<Salary?> GetByIdAsync(int id);
        Task<List<Salary>> GetByEmployeeIdAsync(int employeeId);
        Task<Salary> CreateAsync(Salary entity);
        Task<bool> UpdateAsync(int id, Salary entity);
        Task<bool> DeleteAsync(int id);
    }
}
