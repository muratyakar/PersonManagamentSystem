using AutoMapper;
using LoginsService.Core.DTO;
using LoginsService.Core.Entities;
using LoginsService.Core.Repositories;
using LoginsService.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LoginsServicee.Service
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly IMapper _mapper;

        public LoginService(ILoginRepository loginRepository, IMapper mapper)
        {
            _loginRepository = loginRepository;
            _mapper = mapper;
        }

        public async Task CreateLoginAsync(LoginRecordDto loginRecordDto)
        {
            var entity = _mapper.Map<LoginRecord>(loginRecordDto);
            await _loginRepository.AddAsync(entity);
        }

        public async Task DeleteLoginAsync(int id)
        {
            await _loginRepository.DeleteAsync(id);
        }

        public async Task<LoginRecordDto> GetLoginByIdAsync(int id)
        {
            var entity = await _loginRepository.GetByIdAsync(id);
            return _mapper.Map<LoginRecordDto>(entity);
        }

        public async Task<IEnumerable<LoginRecordDto>> GetLoginsAsync(int top = 1000)
        {
            var entities = await _loginRepository.GetAllAsync(top);
            return _mapper.Map<IEnumerable<LoginRecordDto>>(entities);
        }

        public async Task UpdateLoginAsync(LoginRecordDto loginRecordDto)
        {
            var entity = _mapper.Map<LoginRecord>(loginRecordDto);
            await _loginRepository.UpdateAsync(entity);
        }
    }
}
