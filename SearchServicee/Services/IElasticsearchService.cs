using SearchService.Models;

namespace SearchService.Services
{
    public interface IElasticsearchService
    {
        
        Task<LeaveSearchResponse<LeaveSearchModel>> SearchLeavesAsync(LeaveSearchRequest request);
        Task<bool> IndexLeaveAsync(LeaveSearchModel leave);
        Task<bool> UpdateLeaveAsync(LeaveSearchModel leave);
        Task<bool> DeleteLeaveAsync(string id);

        
        Task<PersonSearchResponse<PersonSearchModel>> SearchPersonsAsync(PersonSearchRequest request);
        Task<bool> IndexPersonAsync(PersonSearchModel person);
        Task<bool> UpdatePersonAsync(PersonSearchModel person);
        Task<bool> DeletePersonAsync(string id);

        
        Task<bool> CreateIndexAsync();
        Task<bool> DeleteIndexAsync();
        Task<long> GetTotalCountAsync();
    }
}
