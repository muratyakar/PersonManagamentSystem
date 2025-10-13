using CompanyUserService.DTOs;

namespace CompanyUserService.Services.Interfaces
{
    public interface ICompanyUserService
    {
        Task<List<CompanyUserDto>> GetAllAsync();
        Task<CompanyUserDto?> GetByIdAsync(int id);
        Task AddAsync(CompanyUserCreateDto dto);
        Task<bool> UpdateAsync(int id, CompanyUserCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
