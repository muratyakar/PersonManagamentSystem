using AutoMapper;
using DocumentApprovalService.Entities;
using DocumentApprovalService.Models;
using DocumentApprovalService.Repositories;
using DocumentApprovalService.Services.Interfaces;
using DocumentApprovalService.Utils;

namespace DocumentApprovalService.Services
{
    public class DocumentApprovalsService : IDocumentApprovalService
    {
        private readonly IDocumentApprovalRepository _repository;
        private readonly IMapper _mapper;

        public DocumentApprovalsService(IDocumentApprovalRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task AddAsync(DocumentApprovalRequest request)
        {
            if (!ValidationHelper.IsNotEmpty(request.ApprovalName))
                throw new ArgumentException("Title is required.");

            if (!ValidationHelper.IsValidDate(request.DocumentSignedDate))
                throw new ArgumentException("RequestDate is not valid.");

            var entity = _mapper.Map<DocumentApproval>(request);
            await _repository.AddAsync(entity);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<List<DocumentApprovalResponse>> GetAllAsync()
        {
            var approvals = await _repository.GetAllAsync();
            return _mapper.Map<List<DocumentApprovalResponse>>(approvals);
        }

        public async Task<DocumentApprovalResponse?> GetByIdAsync(int id)
        {
            var approval = await _repository.GetByIdAsync(id);
            return approval == null ? null : _mapper.Map<DocumentApprovalResponse>(approval);
        }

        public async Task UpdateAsync(int id, DocumentApprovalRequest request)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            if (!ValidationHelper.IsNotEmpty(request.ApprovalName))
                throw new ArgumentException("Title is required.");

            if (!ValidationHelper.IsValidDate(request.DocumentSignedDate))
                throw new ArgumentException("RequestDate is not valid.");

            _mapper.Map(request, existing);
            await _repository.UpdateAsync(existing);
        }
    }
}
