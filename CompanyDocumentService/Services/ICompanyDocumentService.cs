using CompanyDocumentService.Models;

namespace CompanyDocumentService.Services
{
    public interface ICompanyDocumentService
    {
        Task<IEnumerable<CompanyDocumentResponse>> GetAllAsync();
        Task<CompanyDocumentResponse?> GetByIdAsync(int id);
        Task<CompanyDocumentResponse> CreateAsync(CompanyDocumentRequest request);
        Task<bool> UpdateAsync(int id, CompanyDocumentRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
