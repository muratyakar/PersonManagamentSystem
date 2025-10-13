using DocumentDataService.Models;

namespace DocumentDataService.Services.Interfaces
{
    public interface IDocumentDataService
    {
        Task<List<DocumentDataResponse>> GetAllAsync();
        Task<DocumentDataResponse?> GetByIdAsync(int id);
        Task AddAsync(DocumentDataRequest request);
        Task UpdateAsync(int id, DocumentDataRequest request);
        Task DeleteAsync(int id);
    }
}
