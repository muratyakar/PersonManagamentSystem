using LogsService.Data;
using LogsService.Entities;
using LogsService.Models;
using Microsoft.EntityFrameworkCore;

namespace LogsService.Services
{
    public class LoginLogService : ILoginLogService
    {
        private readonly ApplicationDbContext _context;

        public LoginLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(LoginLogRequest request)
        {
            var log = new LoginLog
            {
                LoginId = request.LoginId,
                ActionTime = request.ActionTime,
                Url = request.Url
            };

            _context.LoginLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var log = await _context.LoginLogs.FindAsync(id);
            if (log == null)
                return;

            _context.LoginLogs.Remove(log);
            await _context.SaveChangesAsync();
        }

        public async Task<List<LoginLogResponse>> GetAllAsync()
        {
            return await _context.LoginLogs
                .Select(log => new LoginLogResponse
                {
                    Id = log.Id,
                    LoginId = log.LoginId,
                    ActionTime = log.ActionTime,
                    Url = log.Url
                })
                .ToListAsync();
        }

        public async Task<LoginLogResponse?> GetByIdAsync(int id)
        {
            var log = await _context.LoginLogs.FindAsync(id);
            if (log == null)
                return null;

            return new LoginLogResponse
            {
                Id = log.Id,
                LoginId = log.LoginId,
                ActionTime = log.ActionTime,
                Url = log.Url
            };
        }

        public async Task UpdateAsync(int id, LoginLogRequest request)
        {
            var log = await _context.LoginLogs.FindAsync(id);
            if (log == null)
                return;

            log.LoginId = request.LoginId;
            log.ActionTime = request.ActionTime;
            log.Url = request.Url;

            await _context.SaveChangesAsync();
        }
    }
}
