using LoginsService.Core.DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginsService.Core.Services
{
    public interface ILoginService
    {
        Task<IEnumerable<LoginRecordDto>> GetLoginsAsync(int top = 1000);
        Task<LoginRecordDto> GetLoginByIdAsync(int id);
        Task CreateLoginAsync(LoginRecordDto loginRecordDto);
        Task UpdateLoginAsync(LoginRecordDto loginRecordDto);
        Task DeleteLoginAsync(int id);
    }
}
