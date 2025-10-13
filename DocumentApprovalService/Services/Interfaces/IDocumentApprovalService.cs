using DocumentApprovalService.Models;

namespace DocumentApprovalService.Services.Interfaces
{
    public interface IDocumentApprovalService
    {
        Task<List<DocumentApprovalResponse>> GetAllAsync();
        Task<DocumentApprovalResponse?> GetByIdAsync(int id);
        Task AddAsync(DocumentApprovalRequest request);
        Task UpdateAsync(int id, DocumentApprovalRequest request);
        Task DeleteAsync(int id);
    }
}
