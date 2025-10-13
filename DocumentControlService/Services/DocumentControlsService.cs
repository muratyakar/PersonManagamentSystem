using AutoMapper;
using DocumentControlService.Data;
using DocumentControlService.Dtos;
using DocumentControlService.Entities;
using DocumentControlService.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DocumentControlService.Services
{
    public class DocumentControlsService : IDocumentControlService
    {
        private readonly DocumentControlDbContext _context;
        private readonly IMapper _mapper;

        public DocumentControlsService(DocumentControlDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DocumentControlResponse> CreateAsync(DocumentControlCreateRequest request)
        {
            var entity = _mapper.Map<DocumentControl>(request);
            entity.CreatedAt = DateTime.Now;
            entity.IsDeleted = false;
            entity.IsLocked = false;

            _context.DocumentControls.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<DocumentControlResponse>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var document = await _context.DocumentControls.FindAsync(id);
            if (document == null || document.IsDeleted) return false;
            
            document.IsDeleted = true;
            document.UpdatedAt = DateTime.Now;

            _context.DocumentControls.Remove(document);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<DocumentControlResponse>> GetAllAsync()
        {
            var documents = await _context.DocumentControls
                .Where(d => !d.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<DocumentControlResponse>>(documents);
        }

        public async Task<DocumentControlResponse?> GetByIdAsync(int id)
        {
            var document = await _context.DocumentControls
                .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);

            return document == null ? null : _mapper.Map<DocumentControlResponse>(document);
        }

        public async Task<List<DocumentControlResponse>> GetByPersonelIdAsync(int personelId)
        {
            var documents = await _context.DocumentControls
                .Where(d => d.PersonelId == personelId && !d.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<DocumentControlResponse>>(documents);
        }

        public async Task<bool> UpdateAsync(DocumentControlUpdateRequest request)
        {
            var document = await _context.DocumentControls.FindAsync(request.Id);
            if (document == null || document.IsDeleted) return false;

            _mapper.Map(request, document);
            document.UpdatedAt = DateTime.Now;

            _context.DocumentControls.Update(document);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
