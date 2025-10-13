using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PersonWorkScheduleService.Data;
using PersonWorkScheduleService.DTOs;
using PersonWorkScheduleService.Entities;
using PersonWorkScheduleService.Services.Interfaces;

namespace PersonWorkScheduleService.Services
{
    public class WorkSchedulesService : IWorkScheduleService
    {
        private readonly WorkScheduleDbContext _context;
        private readonly IMapper _mapper;

        public WorkSchedulesService(WorkScheduleDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<WorkScheduleResponse> CreateAsync(WorkScheduleRequest request)
        {
            var entity = _mapper.Map<WorkSchedule>(request);
            entity.CreatedAt = DateTime.Now;
            entity.Deleted = false;

            _context.WorkSchedules.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<WorkScheduleResponse>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.WorkSchedules.FindAsync(id);
            if (entity == null || entity.Deleted)
                return false;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<WorkScheduleResponse>> GetAllAsync()
        {
            var schedules = await _context.WorkSchedules
                .Where(x => !x.Deleted)
                .ToListAsync();

            return _mapper.Map<List<WorkScheduleResponse>>(schedules);
        }

        public async Task<WorkScheduleResponse?> GetByIdAsync(int id)
        {
            var schedule = await _context.WorkSchedules
                .FirstOrDefaultAsync(x => x.Id == id && !x.Deleted);

            return schedule == null ? null : _mapper.Map<WorkScheduleResponse>(schedule);
        }

        public async Task<List<WorkScheduleResponse>> GetByPersonelIdAsync(int personelId)
        {
            var records = await _context.WorkSchedules
                .Where(x => x.PersonelId == personelId && !x.Deleted)
                .ToListAsync();

            return _mapper.Map<List<WorkScheduleResponse>>(records);
        }
    }
}
