using AutoMapper;
using DocumentControlTypeService.Data;
using DocumentControlTypeService.Entities;
using DocumentControlTypeService.Models;
using DocumentControlTypeService.Services.Interfaces;
using DocumentControlTypeService.Utils;
using Microsoft.EntityFrameworkCore;

namespace DocumentControlTypeService.Services
{
    public class DocumentControlTypesService : IDocumentControlTypeService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;


        public DocumentControlTypesService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(DocumentControlTypeRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
                throw new ArgumentException("Created date is not valid.");

            var entity = _mapper.Map<DocumentControlType>(request);
            entity.CreatedAt = request.CreatedAt ?? DateTime.Now;
            entity.Deleted = false;
            entity.Locked = false;

            await _context.DocumentControlTypes.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.DocumentControlTypes.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task<List<DocumentControlTypeResponse>> GetAllAsync()
        {
            var entities = await _context.DocumentControlTypes
                .Where(x => !x.Deleted)
                .ToListAsync();

            return _mapper.Map<List<DocumentControlTypeResponse>>(entities);
        }

        public async Task<DocumentControlTypeResponse?> GetByIdAsync(int id)
        {
            var entity = await _context.DocumentControlTypes.FindAsync(id);
            if (entity == null || entity.Deleted) return null;

            return _mapper.Map<DocumentControlTypeResponse>(entity);
        }

        public async Task UpdateAsync(int id, DocumentControlTypeRequest request)
        {
            var entity = await _context.DocumentControlTypes.FindAsync(id);
            if (entity == null || entity.Deleted) return;

            _mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
