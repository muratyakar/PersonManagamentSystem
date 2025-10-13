using BranchService.Data;
using BranchService.Entities;
using BranchService.Repositories.Interfaces;

namespace BranchService.Repositories
{
    public class BranchRepository : GenericRepository<Branch>, IBranchRepository
    {
        public BranchRepository(AppDbContext context) : base(context)
        {
        }
    }
}
