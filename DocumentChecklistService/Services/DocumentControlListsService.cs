using DocumentControlListService.Data;
using DocumentControlListService.Entities;
using DocumentControlListService.Models;
using DocumentControlListService.Services.Interfaces;
using DocumentControlListService.Utils;
using Microsoft.EntityFrameworkCore;


namespace DocumentControlListService.Services
{
    public class DocumentControlListsService : IDocumentControlListService
    {
        private readonly ApplicationDbContext _context;

        public DocumentControlListsService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DocumentControlListRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
                throw new ArgumentException("Geçersiz tarih.");

            var entity = new DocumentControlList
            {
                DocumentControlTypeId = request.DocumentControlTypeId,
                DocumentTypeId = request.DocumentTypeId,
                IsMandatory = request.IsMandatory,
                Locked = false,
                Deleted = false,
                CreatedAt = request.CreatedAt.Value
            };

            await _context.DocumentControlLists.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.DocumentControlLists.FindAsync(id);
            if (entity == null || entity.Deleted)
                return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task<List<DocumentControlListResponse>> GetAllAsync()
        {
            return await _context.DocumentControlLists
                .Where(x => !x.Deleted)
                .Select(x => new DocumentControlListResponse
                {
                    Id = x.Id,
                    DocumentControlTypeId = x.DocumentControlTypeId,
                    DocumentTypeId = x.DocumentTypeId,
                    IsMandatory = x.IsMandatory,
                    Locked = x.Locked,
                    Deleted = x.Deleted,
                    CreatedAt = x.CreatedAt,
                    UpdatedAt = x.UpdatedAt
                })
                .ToListAsync();
        }

        public async Task<DocumentControlListResponse?> GetByIdAsync(int id)
        {
            var entity = await _context.DocumentControlLists.FindAsync(id);
            if (entity == null || entity.Deleted)
                return null;

            return new DocumentControlListResponse
            {
                Id = entity.Id,
                DocumentControlTypeId = entity.DocumentControlTypeId,
                DocumentTypeId = entity.DocumentTypeId,
                IsMandatory = entity.IsMandatory,
                Locked = entity.Locked,
                Deleted = entity.Deleted,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }

        public async Task UpdateAsync(int id, DocumentControlListRequest request)
        {
            var entity = await _context.DocumentControlLists.FindAsync(id);
            if (entity == null || entity.Deleted)
                return;

            entity.DocumentControlTypeId = request.DocumentControlTypeId;
            entity.DocumentTypeId = request.DocumentTypeId;
            entity.IsMandatory = request.IsMandatory;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
