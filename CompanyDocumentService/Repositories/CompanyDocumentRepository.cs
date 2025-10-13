using CompanyDocumentService.Data;
using CompanyDocumentService.Entities;

namespace CompanyDocumentService.Repositories
{
    public class CompanyDocumentRepository : Repository<CompanyDocument>, ICompanyDocumentRepository
    {
        public CompanyDocumentRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
