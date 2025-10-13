using AutoMapper;
using DocumentDataService.Data;
using DocumentDataService.Entities;
using DocumentDataService.Models;
using DocumentDataService.Services.Interfaces;
using DocumentDataService.Utils;
using Microsoft.EntityFrameworkCore;

namespace DocumentDataService.Services
{
    public class DocumentDatasService : IDocumentDataService
    {
        private readonly ApplicationDbContext _context;
        private readonly IMapper _mapper;

        public DocumentDatasService(ApplicationDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(DocumentDataRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
            {
                throw new ArgumentException("Invalid created date.");
            }
               
            var entity = _mapper.Map<DocumentData>(request);
            entity.CreatedAt = DateTime.Now;
            entity.Deleted = false;

            await _context.DocumentDatas.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.DocumentDatas.FindAsync(id);
            if (entity == null || entity.Deleted)
                return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }

        public async Task<List<DocumentDataResponse>> GetAllAsync()
        {
            var entities = await _context.DocumentDatas
                .Where(d => !d.Deleted)
                .ToListAsync();

            return _mapper.Map<List<DocumentDataResponse>>(entities);
        }

        public async Task<DocumentDataResponse?> GetByIdAsync(int id)
        {
            var entity = await _context.DocumentDatas.FindAsync(id);
            if (entity == null || entity.Deleted)
                return null;

            return _mapper.Map<DocumentDataResponse>(entity);
        }

        public async Task UpdateAsync(int id, DocumentDataRequest request)
        {
            var entity = await _context.DocumentDatas.FindAsync(id);
            if (entity == null || entity.Deleted)
                return;

            _mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.Now;

            await _context.SaveChangesAsync();
        }
    }
}
