using UserService.Models;

namespace UserService.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponse>> GetAllAsync();
        Task<UserResponse?> GetByIdAsync(int id);
        Task AddAsync(UserRequest request);
        Task UpdateAsync(int id, UserRequest request);
        Task DeleteAsync(int id);
    }
}
