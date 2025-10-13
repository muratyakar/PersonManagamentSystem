using AutoMapper;
using Microsoft.EntityFrameworkCore;
using SmsApprovalService.Data;
using SmsApprovalService.Entities;
using SmsApprovalService.Models;
using SmsApprovalService.Services.Interfaces;
using SmsApprovalService.Utils;

namespace SmsApprovalService.Services
{
    public class SmsApprovalsService : ISmsApprovalService
    {
        private readonly SmsApprovalDbContext _context;
        private readonly IMapper _mapper;

        public SmsApprovalsService(SmsApprovalDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task AddAsync(SmsApprovalRequest request)
        {
            if (!ValidationHelper.IsValidPhoneNumber(request.PhoneNumber))
            {
                throw new ArgumentException("Phone number format is invalid.");
            }


            var approval = _mapper.Map<SmsApproval>(request);
            await _context.SmsApprovals.AddAsync(approval);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var existing = await _context.SmsApprovals.FindAsync(id);
            if (existing != null) return;

            _context.SmsApprovals.Remove(existing);
            await _context.SaveChangesAsync();
        }

        public async Task<List<SmsApprovalResponse>> GetAllAsync()
        {
            var approvals = await _context.SmsApprovals.ToListAsync();
            return _mapper.Map<List<SmsApprovalResponse>>(approvals);
        }

        public async Task<SmsApprovalResponse?> GetByIdAsync(int id)
        {
            var approval = await _context.SmsApprovals.FindAsync(id);
            return approval == null ? null : _mapper.Map<SmsApprovalResponse>(approval);
        }

        public async Task UpdateAsync(int id, SmsApprovalRequest request)
        {
            var existing = await _context.SmsApprovals.FindAsync(id);
            if (existing != null) return;

           _mapper.Map(request, existing);
            await _context.SaveChangesAsync();
        }
    }
}
