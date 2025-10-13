using SmsDetailService.Data;
using SmsDetailService.Entities;
using SmsDetailService.Repositories.Interfaces;

namespace SmsDetailService.Repositories.Implementations
{
    public class SmsDetailRepository : GenericRepository<SmsDetail>, ISmsDetailRepository
    {
        public SmsDetailRepository(SmsDetailDbContext context) : base(context) { }
    }
}
