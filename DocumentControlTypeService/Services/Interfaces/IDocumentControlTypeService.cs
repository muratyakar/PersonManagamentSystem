using DocumentControlTypeService.Models;

namespace DocumentControlTypeService.Services.Interfaces
{
    public interface IDocumentControlTypeService
    {
        Task<List<DocumentControlTypeResponse>> GetAllAsync();
        Task<DocumentControlTypeResponse?> GetByIdAsync(int id);
        Task AddAsync(DocumentControlTypeRequest request);
        Task UpdateAsync(int id, DocumentControlTypeRequest request);
        Task DeleteAsync(int id);
    }
}
