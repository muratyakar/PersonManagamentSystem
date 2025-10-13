using AutoMapper;
using CompanyUserService.DTOs;
using CompanyUserService.Entities;
using CompanyUserService.Repositories.Interfaces;
using CompanyUserService.Services.Interfaces;

namespace CompanyUserService.Services.Implementations
{
    public class CompanyUsersService : ICompanyUserService
    {
        private readonly IGenericRepository<CompanyUser> _repository;
        private readonly IMapper _mapper;

        public CompanyUsersService(IGenericRepository<CompanyUser> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<CompanyUserDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return _mapper.Map<List<CompanyUserDto>>(data);
        }

        public async Task<CompanyUserDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<CompanyUserDto>(entity);
        }

        public async Task AddAsync(CompanyUserCreateDto dto)
        {
            var entity = _mapper.Map<CompanyUser>(dto);
            await _repository.AddAsync(entity);
        }

        public async Task<bool> UpdateAsync(int id, CompanyUserCreateDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return false;

            _mapper.Map(dto, entity);
            await _repository.UpdateAsync(entity);
            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null) return false;

            await _repository.DeleteAsync(id);
            return true;
        }
    }
}
