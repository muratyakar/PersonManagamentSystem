using CompanyService.Entities;

namespace CompanyService.Repositories.Abstract
{
    public interface IFirmRepository : IGenericRepository<Firm>
    {
        Task<IEnumerable<Firm>> GetAcceptedFirmAsync();
    }
}
