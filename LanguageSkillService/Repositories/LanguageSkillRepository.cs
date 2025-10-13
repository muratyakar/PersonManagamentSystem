using LanguageSkillService.Data;
using LanguageSkillService.Entities;
using LanguageSkillService.Repositories.Interfaces;
using LanguageSkillService.Repositories.Interfaces.Base;
using Microsoft.EntityFrameworkCore;

namespace LanguageSkillService.Repositories
{
    public class LanguageSkillRepository : GenericRepository<LanguageSkill>, ILanguageSkillRepository
    {
        private readonly LanguageSkillDbContext _context;

        public LanguageSkillRepository(LanguageSkillDbContext context) : base(context) 
        {
            _context = context;
        }

        public async Task<IEnumerable<LanguageSkill>> GetByPersonIdAsync(int personId)
        {
            return await _context.LanguageSkills
                .Where(x => x.PersonId == personId && !x.Deleted)
                .ToListAsync();
        }
    }
}
