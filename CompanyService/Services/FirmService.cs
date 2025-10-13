using AutoMapper;
using CompanyService.Entities;
using CompanyService.Models.Requests;
using CompanyService.Models.Responses;
using CompanyService.Repositories.Abstract;
using CompanyService.Services.Abstract;

namespace CompanyService.Services
{
    public class FirmService : IFirmService
    {
        private readonly IFirmRepository _firmRepository;
        private readonly IMapper _mapper;

        public FirmService(IFirmRepository firmRepository, IMapper mapper)
        {
            _firmRepository = firmRepository;
            _mapper = mapper;
        }

        public async Task<FirmResponse> CreateAsync(CreateFirmRequest request)
        {
            var firm = _mapper.Map<Firm>(request);
            await _firmRepository.AddAsync(firm);
            await _firmRepository.SaveChangeAsync();
            return _mapper.Map<FirmResponse>(firm);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var firm = await _firmRepository.GetByIdAsync(id);
            if (firm == null) return false;

            _firmRepository.Delete(firm);
            return await _firmRepository.SaveChangeAsync();
        }

        public async Task<IEnumerable<FirmResponse>> GetAcceptedFirmsAsync()
        {
            var firms = await _firmRepository.GetAcceptedFirmAsync();
            return _mapper.Map<IEnumerable<FirmResponse>>(firms);
        }

        public async Task<IEnumerable<FirmResponse>> GetAllAsync()
        {
            var firms = await _firmRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<FirmResponse>>(firms);
        }

        public async Task<FirmResponse> GetByIdAsync(int id)
        {
            var firm = await _firmRepository.GetByIdAsync(id);
            return _mapper.Map<FirmResponse>(firm);
        }

        public async Task<bool> UpdateAsync(int id, CreateFirmRequest request)
        {
            var existingFirm = await _firmRepository.GetByIdAsync(id);
            if (existingFirm == null) return false;

            _mapper.Map(request, existingFirm);
            _firmRepository.Update(existingFirm);
            return await _firmRepository.SaveChangeAsync();
        }
    }
}
