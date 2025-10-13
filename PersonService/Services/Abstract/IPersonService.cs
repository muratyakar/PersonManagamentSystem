using PersonService.Entities;

namespace PersonService.Services.Abstract
{
    public interface IPersonService
    {
        Task<List<Persons>> GetAllAsync();
        Task<Persons?> GetByIdAsync(int id);
        Task<Persons> CreateAsync(Persons request);
        Task<Persons?> UpdateAsync(Persons persons, int id);
        Task<bool> DeleteAsync(int id);
    }
}
