using AutoMapper;
using SmsService.Entities;
using SmsService.Models;
using SmsService.Repositories.Interfaces;
using SmsService.Services.Interfaces;

namespace SmsService.Services
{
    public class SmssService : ISmsService
    {
        private readonly ISmsRepository _repository;
        private readonly IMapper _mapper;

        public SmssService(ISmsRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(SmsRequest request)
        {
            var entity = _mapper.Map<Sms>(request);
            entity.CreatedAt = DateTime.Now;
            entity.CreatedBy = 1;
            entity.Deleted = false;
            entity.Locked = false;

            entity.MessageContent = request.MessageContent;
            entity.TrackingCode = request.TrackingCode;

            await _repository.AddAsync(entity);

        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<SmsResponse>> GetAllAsync()
        {
            var smsList = await _repository.GetAllAsync();
            return _mapper.Map<List<SmsResponse>>(smsList);
        }

        public async Task<SmsResponse?> GetByIdAsync(int id)
        {
            var sms = await _repository.GetByIdAsync(id);
            return sms == null ? null : _mapper.Map<SmsResponse>(sms);
        }

        public async Task UpdateAsync(int id, SmsRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            _mapper.Map(request, existing);
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = 1;

            existing.MessageContent = request.MessageContent;
            existing.TrackingCode = request.TrackingCode;

            await _repository.UpdateAsync(existing);
        }
    }
}
