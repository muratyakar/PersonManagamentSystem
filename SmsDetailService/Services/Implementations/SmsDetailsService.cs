using AutoMapper;
using SmsDetailService.Entities;
using SmsDetailService.Models;
using SmsDetailService.Repositories.Interfaces;
using SmsDetailService.Services.Interfaces;

namespace SmsDetailService.Services.Implementations
{
    public class SmsDetailsService : ISmsDetailService
    {
        private readonly ISmsDetailRepository _repository;
        private readonly IMapper _mapper;

        public SmsDetailsService(ISmsDetailRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<SmsDetailResponse> CreateAsync(SmsDetailRequest request)
        {
            var entity = _mapper.Map<SmsDetail>(request);
            await _repository.AddAsync(entity);
            return _mapper.Map<SmsDetailResponse>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null)
                return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<IEnumerable<SmsDetailResponse>> GetAllAsync()
        {
            var items = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<SmsDetailResponse>>(items);
        }

        public async Task<SmsDetailResponse?> GetByIdAsync(int id)
        {
            var item = await _repository.GetByIdAsync(id);
            return item == null ? null : _mapper.Map<SmsDetailResponse>(item);
        }

        public async Task<bool> UpdateAsync(int id, SmsDetailRequest request)
        {
            var entity = await _repository.GetByIdAsync(id);
            if(entity == null)
                return false;

            _mapper.Map(request, entity);
            await _repository.UpdateAsync(entity);
            return true;
        }
    }
}
