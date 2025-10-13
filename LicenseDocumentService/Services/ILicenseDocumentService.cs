using LicenseDocumentService.DTOs;

namespace LicenseDocumentService.Services
{
    public interface ILicenseDocumentService
    {
        Task<IEnumerable<LicenseDocumentResponse>> GetAllAsync();
        Task<LicenseDocumentResponse?> GetByIdAsync(Guid id);
        Task<LicenseDocumentResponse> CreateAsync(LicenseDocumentRequest request);
        Task<bool> DeleteAsync(Guid id);
        Task<IEnumerable<LicenseDocumentResponse>> GetByPersonelIdAsync(int  personelId);
    }
}
