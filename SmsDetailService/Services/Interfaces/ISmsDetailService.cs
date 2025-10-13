using SmsDetailService.Models;

namespace SmsDetailService.Services.Interfaces
{
    public interface ISmsDetailService
    {
        Task<IEnumerable<SmsDetailResponse>> GetAllAsync();
        Task<SmsDetailResponse?> GetByIdAsync(int id);
        Task<SmsDetailResponse> CreateAsync(SmsDetailRequest request);
        Task<bool> UpdateAsync(int id, SmsDetailRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
