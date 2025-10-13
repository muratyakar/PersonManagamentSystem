using PaymentTypeService.Models.Requests;
using PaymentTypeService.Models.Responses;

namespace PaymentTypeService.Services.Abstract
{
    public interface IExtraPaymentTypeService
    {
        Task<List<ExtraPaymentTypeResponse>> GetAllAsync();
        Task<ExtraPaymentTypeResponse?> GetByIdAsync(int id);
        Task<ExtraPaymentTypeResponse> CreateAsync(CreateExtraPaymentTypeRequest request);
        Task<bool> UpdateAsync(int id, UpdateExtraPaymentTypeRequest request);
        Task<bool> DeleteAsync(int id);
    }
}
