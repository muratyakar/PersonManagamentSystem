using DocumentControlListService.Models;

namespace DocumentControlListService.Services.Interfaces
{
    public interface IDocumentControlListService
    {
        Task<List<DocumentControlListResponse>> GetAllAsync();
        Task<DocumentControlListResponse?> GetByIdAsync(int id);
        Task AddAsync(DocumentControlListRequest request);
        Task UpdateAsync(int id, DocumentControlListRequest request);
        Task DeleteAsync(int id);
    }
}
