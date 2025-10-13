using DocumentControlService.Dtos;

namespace DocumentControlService.Services.Interfaces
{
    public interface IDocumentControlService
    {
        Task<List<DocumentControlResponse>> GetAllAsync();
        Task<DocumentControlResponse?> GetByIdAsync(int id);
        Task<List<DocumentControlResponse>> GetByPersonelIdAsync(int personelId);
        Task<DocumentControlResponse> CreateAsync(DocumentControlCreateRequest request);
        Task<bool> UpdateAsync(DocumentControlUpdateRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
