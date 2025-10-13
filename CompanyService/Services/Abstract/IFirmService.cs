using CompanyService.Models.Requests;
using CompanyService.Models.Responses;

namespace CompanyService.Services.Abstract
{
    public interface IFirmService
    {
        Task<FirmResponse> GetByIdAsync(int id);
        Task<IEnumerable<FirmResponse>> GetAllAsync();
        Task<IEnumerable<FirmResponse>> GetAcceptedFirmsAsync();
        Task<FirmResponse> CreateAsync(CreateFirmRequest request);
        Task<bool> UpdateAsync(int id, CreateFirmRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
