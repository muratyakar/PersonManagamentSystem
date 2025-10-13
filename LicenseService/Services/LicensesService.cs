using AutoMapper;
using LicenseService.Data;
using LicenseService.Entities;
using LicenseService.Models;
using LicenseService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LicenseService.Services
{
    public class LicensesService : ILicenseService
    {
        private readonly LicenseDbContext _context;
        private readonly IMapper _mapper;

        public LicensesService(LicenseDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<LicenseResponse> AddAsync(LicenseRequest request)
        {
            var license = _mapper.Map<License>(request);
            license.Deleted = false;
            license.Locked = false;
            license.CreatedAt = DateTime.Now;

            await _context.Licenses.AddAsync(license);
            await _context.SaveChangesAsync();

            var response = _mapper.Map<LicenseResponse>(license);
            return response;
        }
        

        public async Task<bool> DeleteAsync(int id)
        {
            var license = await _context.Licenses.FindAsync(id);
            if (license == null || license.Deleted) return false;

            license.Deleted = true;
            license.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<LicenseResponse>> GetAllAsync()
        {
            var licenses = await _context.Licenses
                .Where(x => !x.Deleted)
                .ToListAsync();

            return _mapper.Map<List<LicenseResponse>>(licenses);
        }

        public async Task<LicenseResponse?> GetByIdAsync(int id)
        {
            var license = await _context.Licenses.FindAsync(id);
            if (license == null || license.Deleted)
                return null;

            return _mapper.Map<LicenseResponse>(license);
        }

        public async Task<bool>  UpdateAsync(int id, LicenseRequest request)
        {
            var license = await _context.Licenses.FindAsync(id);
            if (license == null || license.Deleted) return false;

            _mapper.Map(request, license);
            license.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
