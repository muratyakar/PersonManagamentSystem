using AutoMapper;
using Microsoft.EntityFrameworkCore;
using OvertimeService.Data;
using OvertimeService.DTOs;
using OvertimeService.Entities;
using OvertimeService.Models;
using OvertimeService.Services.Abstract;
using OvertimeService.Utils;

namespace OvertimeService.Services
{
    public class OvertimesService : IOvertimeService
    {
        private readonly OvertimeDbContext _context;
        private readonly IMapper _mapper;

        public OvertimesService(OvertimeDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<OvertimeResponse> CreateAsync(OvertimeRequest request)
        {
            var overtime = _mapper.Map<Overtime>(request);

            var (hours, minutes) = OvertimeCalculator.CalculateDuration(request.OvertimeStart, request.OvertimeEnd);
            overtime.TotalHours = hours;
            overtime.TotalMinutes = minutes;
            overtime.CreatedAt = DateTime.Now;

            await _context.Overtimes.AddAsync(overtime);
            await _context.SaveChangesAsync();

            return _mapper.Map<OvertimeResponse>(overtime);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var record = await _context.Overtimes.FindAsync(id);
            if (record != null)
                return false;

            _context.Overtimes.Remove(record);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<OvertimeResponse>> GetAllAsync()
        {
            var list = await _context.Overtimes.ToListAsync();
            return _mapper.Map<List<OvertimeResponse>>(list);
        }

        public async Task<OvertimeResponse?> GetByIdAsync(int id)
        {
            var record = await _context.Overtimes.FindAsync(id);
            return record == null ? null : _mapper.Map<OvertimeResponse>(record);
        }

        public async Task<List<OvertimeResponse>> GetByPersonelIdAsync(int personelId)
        {
            var records = await _context.Overtimes
                .Where(o => o.PersonelId == personelId)
                .ToListAsync();

            return _mapper.Map<List<OvertimeResponse>>(records);
        }

        public async Task<List<OvertimeResponse>> GetPendingApprovalsAsync()
        {
            var pending = await _context.Overtimes
                .Where(o => !o.IsApproved && !o.IsRejected)
                .ToListAsync();

            return _mapper.Map<List<OvertimeResponse>>(pending);
        }

        public async Task<OvertimeSummaryResponse> GetPersonelSummaryAsync(int personelId)
        {
            var personelRecords = await _context.Overtimes
                .Where(o => o.PersonelId == personelId)
                .ToListAsync();

            var totalMinutes = personelRecords.Sum(o => o.TotalMinutes);
            var totalHours = personelRecords.Sum (o => o.TotalHours);
            var lastDate = personelRecords.OrderByDescending(o => o.OvertimeEnd).FirstOrDefault()?.OvertimeEnd;

            return new OvertimeSummaryResponse
            {
                PersonelId = personelId,
                TotalOvertimeCount = personelRecords.Count,
                TotalHours = totalHours,
                TotalMinutes = totalMinutes,
                LastOvertimeDate = lastDate
            };
        }
    }
}
