using KonturService.Data;
using KonturService.Entities;

namespace KonturService.Repositories.Concrete
{
    public class KonturRepository : BaseRepository<Kontur>
    {
        public KonturRepository(AppDbContext context) : base(context)
        {
        }
    }
}
