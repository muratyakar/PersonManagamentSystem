using DocumentUploadService.Models;

namespace DocumentUploadService.Services.Interfaces
{
    public interface IDocumentUploadService
    {
        Task<List<DocumentUploadResponse>> GetAllAsync();
        Task<DocumentUploadResponse?> GetByIdAsync(int id);
        Task AddAsync(DocumentUploadRequest request);
        Task UpdateAsync(int id, DocumentUploadRequest request);
        Task DeleteAsync(int id);
    }
}
