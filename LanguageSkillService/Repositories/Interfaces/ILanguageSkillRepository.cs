using LanguageSkillService.Entities;
using LanguageSkillService.Repositories.Interfaces.Base;

namespace LanguageSkillService.Repositories.Interfaces
{
    public interface ILanguageSkillRepository : IGenericRepository<LanguageSkill>
    {
        Task<IEnumerable<LanguageSkill>> GetByPersonIdAsync(int personId);
    }
}
