using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography.Xml;
using WorkScheduleService.Data;
using WorkScheduleService.Entities;
using WorkScheduleService.Models;
using WorkScheduleService.Services.Interfaces;

namespace WorkScheduleService.Services
{
    public class WorkSchedulesService : IWorkScheduleService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public WorkSchedulesService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(WorkScheduleRequest request)
        {
            var entity = _mapper.Map<WorkSchedule>(request);

            entity.Locked = false;
            entity.Deleted = false;
            entity.CreatedAt = DateTime.Now;

            await _context.WorkSchedules.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.WorkSchedules.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task<List<WorkScheduleResponse>> GetAllAsync()
        {
            var entities = await _context.WorkSchedules
                .Where(x => !x.Deleted)
                .ToListAsync();

            return _mapper.Map<List<WorkScheduleResponse>>(entities);
        }

        public async Task<List<WorkScheduleResponse>> GetAllAsync(WorkScheduleQueryRequest request)
        {
            var query = _context.WorkSchedules
                .Where(x => !x.Deleted);

            if (request.CompanyId.HasValue)
                query = query.Where(x => x.CompanyId ==  request.CompanyId);

            if (request.BranchId.HasValue)
                query = query.Where(x => x.BranchId == request.BranchId);

            if (request.DepartmentId.HasValue)
                query = query.Where(x => x.DepartmentId == request.DepartmentId);

            if (request.StartDate.HasValue)
                query = query.Where(x => x.StartDate == request.StartDate);

            if (request.EndDate.HasValue)
                query = query.Where(x => x.EndDate == request.EndDate);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                query = query.Where(x =>
                        x.CalendarName.Contains(request.Search) ||
                        x.Description.Contains(request.Search));
            }

            var skip = (request.Page -1) * request.PageSize;

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip(skip)
                .Take(request.PageSize)
                .Select(x => new WorkScheduleResponse
                {
                    Id = x.Id,
                    CompanyId = x.CompanyId,
                    BranchId = x.BranchId,
                    DepartmentId = x.DepartmentId,
                    Description = x.Description,
                    CalendarName = x.CalendarName,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                }).ToListAsync();

        }

        public async Task<WorkScheduleResponse?> GetByIdAsync(int id)
        {
            var entity = await _context.WorkSchedules.FindAsync(id);
            if (entity == null || entity.Deleted)
                return null;

            return _mapper.Map<WorkScheduleResponse>(entity);
        }

        public async Task UpdateAsync(int id, WorkScheduleRequest request)
        {
            var entity = await _context.WorkSchedules.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            _mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
