using AutoMapper;
using FcmTokenService.Entities;
using FcmTokenService.Models;
using FcmTokenService.Repositories;
using FcmTokenService.Utils;

namespace FcmTokenService.Services
{
    public class FcmTokensService : IFcmTokenService
    {
        private readonly IFcmTokenRepository _repository;
        private readonly IMapper _mapper;

        public FcmTokensService(IFcmTokenRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<FcmTokenResponse> CreateAsync(FcmTokenRequest request)
        {
            var entity = _mapper.Map<FcmToken>(request);
            await _repository.AddAsync(entity);
            return _mapper.Map<FcmTokenResponse>(entity);
        }

        public string Create(FcmTokenRequest request)
        {
            var token = _mapper.Map<FcmToken>(request);
            _repository.AddAsync(token);
            return "FCM token başarıyla kaydedildi.";
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var token = await _repository.GetByIdAsync(id);
            if ( token == null)
                return false;

            await _repository.DeleteAsync(id);
            return true;
        }

        public async Task<List<FcmTokenResponse>> GetAllAsync()
        {
            var tokens = await _repository.GetAllAsync();
            return _mapper.Map<List<FcmTokenResponse>>(tokens);
        }

        public async Task<FcmTokenResponse?> GetByIdAsync(int id)
        {
            var token = await _repository.GetByIdAsync(id);
            return token == null ? null : _mapper.Map<FcmTokenResponse>(token);
        }

        public async Task<List<FcmTokenResponse>> GetPersonelIdAsync(int personelId)
        {
            var tokens = await _repository.GetByPersonelIdAsync(personelId);
            return _mapper.Map<List<FcmTokenResponse>>(tokens);
        }

        public async Task<bool> UpdateAsync(int id, FcmTokenRequest request)
        {
            var token = await _repository.GetByIdAsync(id);
            if (token == null) 
                return false;

            token.PersonelId = request.PersonelId;
            token.FcmTokenValue = request.FcmTokenValue;

            await _repository.UpdateAsync(token);
            return true;
        }
    }
}
