using AutoMapper;
using CityService.Entities;
using CityService.Models;
using CityService.Repositories.Interfaces;
using CityService.Services.Interfaces;

namespace CityService.Services
{
    public class CitysService : ICityService
    {
        private readonly IGenericRepository<City> _cityRepository;
        private readonly IMapper _mapper;

        public CitysService(IGenericRepository<City> cityRepository, IMapper mapper)
        {
            _cityRepository = cityRepository;
            _mapper = mapper;
        }

        public async Task AddAsync(CityRequest request)
        {
            var entity = _mapper.Map<City>(request);
            await _cityRepository.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _cityRepository.GetByIdAsync(id);
            if (existing == null) return;

            await _cityRepository.DeleteAsync(existing);
        }

        public async Task<List<CityResponse>> GetAllAsync()
        {
            var cities = await _cityRepository.GetAllAsync();
            return _mapper.Map<List<CityResponse>>(cities);
        }

        public async Task<CityResponse?> GetByIdAsync(int id)
        {
            var city = await _cityRepository.GetByIdAsync(id);
            return _mapper.Map<CityResponse?>(city);
        }

        public async Task UpdateAsync(int id, CityRequest request)
        {
            var existing = await _cityRepository.GetByIdAsync(id);
            if (existing == null) return;

            _mapper.Map(request, existing);
            await _cityRepository.UpdateAsync(existing);
        }
    }
}
