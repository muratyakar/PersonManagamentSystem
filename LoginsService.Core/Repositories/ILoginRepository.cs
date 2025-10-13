using LoginsService.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginsService.Core.Repositories
{
    public interface ILoginRepository
    {
        Task<IEnumerable<LoginRecord>> GetAllAsync(int top = 1000);
        Task<LoginRecord> GetByIdAsync(int id);
        Task AddAsync(LoginRecord loginRecord);
        Task UpdateAsync(LoginRecord loginRecord);
        Task DeleteAsync(int id);
    }
}
