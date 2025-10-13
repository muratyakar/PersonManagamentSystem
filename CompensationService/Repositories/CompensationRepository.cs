using CompensationService.Data;
using CompensationService.Entities;
using CompensationService.Repositories.Abstract;

namespace CompensationService.Repositories
{
    public class CompensationRepository : Repository<Compensation>, ICompensationRepository
    {
        public CompensationRepository(AppDbContext context) : base(context)
        {
        }
    }
}
