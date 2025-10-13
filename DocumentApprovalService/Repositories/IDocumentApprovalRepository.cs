using DocumentApprovalService.Entities;

namespace DocumentApprovalService.Repositories
{
    public interface IDocumentApprovalRepository
    {
        Task<List<DocumentApproval>> GetAllAsync();
        Task<DocumentApproval?> GetByIdAsync(int id);
        Task AddAsync(DocumentApproval document);
        Task UpdateAsync(DocumentApproval document);
        Task DeleteAsync(int id);
    }
}
