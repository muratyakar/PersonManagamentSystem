using DocumentGroupService.Models;

namespace DocumentGroupService.Services.Interfaces
{
    public interface IDocumentGroupService
    {
        Task<List<DocumentGroupResponse>> GetAllAsync();
        Task<DocumentGroupResponse?> GetByIdAsync(int id);
        Task AddAsync(DocumentGroupRequest request);
        Task UpdateAsync(int id, DocumentGroupRequest request);
        Task DeleteAsync(int id);
    }
}
