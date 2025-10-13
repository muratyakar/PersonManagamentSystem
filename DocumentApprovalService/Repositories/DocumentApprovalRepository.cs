using DocumentApprovalService.Data;
using DocumentApprovalService.Entities;
using Microsoft.EntityFrameworkCore;

namespace DocumentApprovalService.Repositories
{
    public class DocumentApprovalRepository : IDocumentApprovalRepository
    {
        private readonly DocumentApprovalDbContext _context;

        public DocumentApprovalRepository(DocumentApprovalDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(DocumentApproval document)
        {
            await _context.DocumentApprovals.AddAsync(document);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.DocumentApprovals.FindAsync(id);
            if (entity != null)
            {
                _context.DocumentApprovals.Remove(entity);
                await _context.SaveChangesAsync();
            }

        }

        public async Task<List<DocumentApproval>> GetAllAsync()
        {
            return await _context.DocumentApprovals.ToListAsync();
        }

        public async Task<DocumentApproval?> GetByIdAsync(int id)
        {
            return await _context.DocumentApprovals.FindAsync(id);
        }

        public async Task UpdateAsync(DocumentApproval document)
        {
            _context.DocumentApprovals.Update(document);
            await _context.SaveChangesAsync();
        }
    }
}
