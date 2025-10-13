using SmsSettingsService.DTOs;

namespace SmsSettingsService.Services.Interfaces
{
    public interface ISmsSettingService
    {
        Task<List<SmsSettingDto>> GetAllAsync();
        Task<SmsSettingDto?> GetByIdAsync(int id);
        Task AddAsync(SmsSettingCreateDto dto);
        Task UpdateAsync(int id, SmsSettingCreateDto dto);
        Task DeleteAsync(int id);
    }
}
