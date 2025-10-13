using AutoMapper;
using LoginService.Data;
using LoginService.Entities;
using LoginService.Models;
using LoginService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LoginService.Services
{
    public class LoginsService : ILoginService
    {
        private readonly LoginDbContext _context;
        private readonly IMapper _mapper;

        public LoginsService(LoginDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(LoginRequest request)
        {
            var login = _mapper.Map<Login>(request);
            await _context.Logins.AddAsync(login);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var login = await _context.Logins.FindAsync(id);
            if (login == null) return;

            _context.Logins.Remove(login);
            await _context.SaveChangesAsync();
        }

        public async Task<List<LoginResponse>> GetAllAsync()
        {
            var logins = await _context.Logins.ToListAsync();
            return _mapper.Map<List<LoginResponse>>(logins);
        }

        public async Task<LoginResponse> GetByIdAsync(int id)
        {
            var login = await _context.Logins.FindAsync(id);
            return login == null ? null : _mapper.Map<LoginResponse>(login);
        }

        public async Task UpdateAsync(int id, LoginRequest request)
        {
            var login = await _context.Logins.FindAsync(id);
            if (login == null) return;

            _mapper.Map(request, login);
            await _context.SaveChangesAsync();
        }
    }
}
