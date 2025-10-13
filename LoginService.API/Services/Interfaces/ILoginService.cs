using LoginService.Models;

namespace LoginService.Services.Interfaces
{
    public interface ILoginService
    {
        Task<List<LoginResponse>> GetAllAsync();
        Task<LoginResponse> GetByIdAsync(int id);
        Task AddAsync(LoginRequest request);
        Task UpdateAsync(int id, LoginRequest request);
        Task DeleteAsync(int id);
    }
}
