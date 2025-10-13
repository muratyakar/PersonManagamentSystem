using DebitService.Models;

namespace DebitService.Services.Interfaces
{
    public interface IDebitService
    {
        Task<List<DebitResponse>> GetAllAsync();
        Task<DebitResponse?> GetByIdAsync(int id);
        Task<DebitResponse> CreateAsync(DebitRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
