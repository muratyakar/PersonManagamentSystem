using AutoMapper;
using SmsSettingsService.DTOs;
using SmsSettingsService.Entities;
using SmsSettingsService.Repositories.Interfaces;
using SmsSettingsService.Services.Interfaces;

namespace SmsSettingsService.Services
{
    public class SmsSettingService : ISmsSettingService
    {
        private readonly IGenericRepository<SmsSetting> _repository;
        private readonly IMapper _mapper;

        public SmsSettingService(IGenericRepository<SmsSetting> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<SmsSettingDto>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync();
            return _mapper.Map<List<SmsSettingDto>>(list);
        }

        public async Task<SmsSettingDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return _mapper.Map<SmsSettingDto>(entity);
        }

        public async Task AddAsync(SmsSettingCreateDto dto)
        {
            var entity = _mapper.Map<SmsSetting>(dto);
            entity.CreatedDate = DateTime.UtcNow;
            entity.Locked = false;
            entity.Deleted = false;
            await _repository.AddAsync(entity);
        }

        public async Task UpdateAsync(int id, SmsSettingCreateDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return;

            _mapper.Map(dto, entity);
            entity.UpdatedDate = DateTime.UtcNow;
            await _repository.UpdateAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
