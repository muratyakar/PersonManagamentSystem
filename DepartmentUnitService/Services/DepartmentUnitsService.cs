using AutoMapper;
using DepartmentUnitService.Data;
using DepartmentUnitService.Entities;
using DepartmentUnitService.Mapping;
using DepartmentUnitService.Models;
using DepartmentUnitService.Services.Interfaces;
using DepartmentUnitService.Utils;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;

namespace DepartmentUnitService.Services
{
    public class DepartmentUnitsService : IDepartmentUnitService
    {
        private readonly DepartmentUnitDbContext _context;
        private readonly IMapper _mapper;

        public DepartmentUnitsService(DepartmentUnitDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(DepartmentUnitRequest request)
        {
            if (!StringHelper.IsValidLength(request.UnitName, 100))
                throw new ArgumentException("Unit name is too long or invalid.");

            var entity = _mapper.Map<DepartmentUnit>(request);
            entity.CreatedAt = DateTime.Now;
            entity.Deleted = false;
            entity.Locked = false;

            await _context.DepartmentUnits.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.DepartmentUnits.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task<List<DepartmentUnitResponse>> GetAllAsync()
        {
            var units = await _context.DepartmentUnits
                .Where(x => !x.Deleted)
                .ToListAsync();

            return _mapper.Map<List<DepartmentUnitResponse>>(units);
        }

        public async Task<DepartmentUnitResponse?> GetByIdAsync(int id)
        {
            var unit = await _context.DepartmentUnits.FindAsync(id);
            if (unit == null || unit.Deleted) return null;

            return _mapper.Map<DepartmentUnitResponse>(unit);
        }

        public async Task UpdateAsync(int id, DepartmentUnitRequest request)
        {
            var entity = await _context.DepartmentUnits.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            if (!StringHelper.IsValidLength(request.UnitName, 100))
                throw new ArgumentException("Unit name is too long or invalid.");

            _mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
