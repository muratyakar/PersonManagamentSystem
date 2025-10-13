using AutoMapper;
using LicenseDocumentService.Data;
using LicenseDocumentService.DTOs;
using LicenseDocumentService.Entities;
using LicenseDocumentService.Utils;
using Microsoft.EntityFrameworkCore;

namespace LicenseDocumentService.Services
{
    public class LicenseDocumentsService : ILicenseDocumentService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public LicenseDocumentsService(AppDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<LicenseDocumentResponse> CreateAsync(LicenseDocumentRequest request)
        {
            if (!LicenseDocumentValidator.IsValidDate(request.Date))
                throw new ArgumentException("Belge tarihi bugünden ileri olamaz.");

            if (!LicenseDocumentValidator.IsLicenseNumberValid(request.LicenseNumber))
                throw new ArgumentException("Lisans numarası geçerli değil.");

            var entity = _mapper.Map<LicenseDocument>(request);
            entity.Id = Guid.NewGuid();
            entity.CreatedAt = DateTime.Now;

            _context.LicenseDocuments.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<LicenseDocumentResponse>(entity);
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var entity = await _context.LicenseDocuments.FirstOrDefaultAsync(x => x.Id == id);
            if (entity == null || entity.Deleted)
                return false;

            entity.Deleted = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<IEnumerable<LicenseDocumentResponse>> GetAllAsync()
        {
            var documents = await _context.LicenseDocuments
                .Where(x => !x.Deleted)
                .ToListAsync();
            return _mapper.Map<IEnumerable<LicenseDocumentResponse>>(documents);
        }

        public async Task<LicenseDocumentResponse?> GetByIdAsync(Guid id)
        {
            var doc = await _context.LicenseDocuments
                .FirstOrDefaultAsync(x => x.Id == id && !x.Deleted);
            return doc == null ? null : _mapper.Map<LicenseDocumentResponse>(doc);
        }

        public async Task<IEnumerable<LicenseDocumentResponse>> GetByPersonelIdAsync(int personelId)
        {
            var result = await _context.LicenseDocuments
                .Where(x => x.PersonelId == personelId && !x.Deleted)
                .ToListAsync();

            return _mapper.Map<IEnumerable<LicenseDocumentResponse>>(result);
        }
    }
}
