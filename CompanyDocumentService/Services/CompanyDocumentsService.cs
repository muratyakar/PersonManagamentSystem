using AutoMapper;
using CompanyDocumentService.Entities;
using CompanyDocumentService.Models;
using CompanyDocumentService.Repositories;

namespace CompanyDocumentService.Services
{
    public class CompanyDocumentsService : ICompanyDocumentService
    {
        private readonly ICompanyDocumentRepository _repository;
        private readonly IMapper _mapper;

        public CompanyDocumentsService(ICompanyDocumentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CompanyDocumentResponse> CreateAsync(CompanyDocumentRequest request)
        {
            var entity = _mapper.Map<CompanyDocument>(request);
            await _repository.AddAsync(entity);
            await _repository.SaveChangeAsync();
            return _mapper.Map<CompanyDocumentResponse>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            await _repository.DeleteAsync(existing);
            await _repository.SaveChangeAsync();
            return true;
        }

        public async Task<IEnumerable<CompanyDocumentResponse>> GetAllAsync()
        {
            var entities = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CompanyDocumentResponse>>(entities);
        }

        public async Task<CompanyDocumentResponse?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<CompanyDocumentResponse>(entity);
        }

        public async Task<bool> UpdateAsync(int id, CompanyDocumentRequest request)
        {
            var existing =await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            _mapper.Map(request, existing);
            await _repository.UpdateAsync(existing);
            await _repository.SaveChangeAsync();
            return true;
        }
    }
}
