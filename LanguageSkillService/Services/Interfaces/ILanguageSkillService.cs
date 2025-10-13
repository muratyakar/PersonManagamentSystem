using LanguageSkillService.DTOs;

namespace LanguageSkillService.Services.Interfaces
{
    public interface ILanguageSkillService
    {
        Task<IEnumerable<LanguageSkillResponseDto>> GetAllAsync();
        Task<LanguageSkillResponseDto?> GetByIdAsync(int id);
        Task<IEnumerable<LanguageSkillResponseDto>> GetByPersonIdAsync(int personId);
        Task<LanguageSkillResponseDto> CreateAsync(LanguageSkillCreateDto dto);
        Task<bool> UpdateAsync(int id, LanguageSkillCreateDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
