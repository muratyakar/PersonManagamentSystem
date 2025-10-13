using AutoMapper;
using DocumentUploadService.Data;
using DocumentUploadService.Entities;
using DocumentUploadService.Models;
using DocumentUploadService.Services.Interfaces;
using DocumentUploadService.Utils;
using Microsoft.EntityFrameworkCore;

namespace DocumentUploadService.Services
{
    public class DocumentUploadsService : IDocumentUploadService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public DocumentUploadsService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(DocumentUploadRequest request)
        {
            var entity = _mapper.Map<DocumentUpload>(request);
            entity.FileName = StringHelper.TrimOrNull(entity.FileName);
            entity.OriginalFileName = StringHelper.TrimOrNull(entity.OriginalFileName);
            entity.CreatedAt = DateTime.Now;
            entity.Deleted = false;
            entity.Locked = false;

            await _context.DocumentUploads.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.DocumentUploads.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task<List<DocumentUploadResponse>> GetAllAsync()
        {
            var uploads = await _context.DocumentUploads
                .Where(x => !x.Deleted)
                .ToListAsync();

            return _mapper.Map<List<DocumentUploadResponse>>(uploads);
        }

        public async Task<DocumentUploadResponse?> GetByIdAsync(int id)
        {
            var entity = await _context.DocumentUploads.FindAsync(id);
            if (entity == null) return null;

            return _mapper.Map<DocumentUploadResponse>(entity);
        }

        public async Task UpdateAsync(int id, DocumentUploadRequest request)
        {
            var entity = await _context.DocumentUploads.FindAsync(id);
            if (entity == null) return;

            _mapper.Map(request, entity);
            entity.FileName = StringHelper.TrimOrNull(entity.FileName);
            entity.OriginalFileName = StringHelper.TrimOrNull(entity.OriginalFileName);
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
