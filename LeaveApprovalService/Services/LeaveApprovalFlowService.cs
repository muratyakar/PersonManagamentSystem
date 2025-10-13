using LeaveApprovalService.Data;
using LeaveApprovalService.Entities;
using Microsoft.EntityFrameworkCore;

namespace LeaveApprovalService.Services
{
    public class LeaveApprovalFlowService : ILeaveApprovalFlowService
    {
        private readonly LeaveApprovalDbContext _dbContext;

        public LeaveApprovalFlowService(LeaveApprovalDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<LeaveApprovalFlow> CreateAsync(LeaveApprovalFlow approvalFlow)
        {
            approvalFlow.KayT = DateTime.Now;
            _dbContext.LeaveApprovalFlows.Add(approvalFlow);
            await _dbContext.SaveChangesAsync();
            return approvalFlow;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _dbContext.LeaveApprovalFlows.FirstOrDefaultAsync(f => f.Ind == id && !f.Deleted);
            if (entity == null)
                return false;

            entity.Deleted = true;
            entity.DegT = DateTime.Now;

            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<LeaveApprovalFlow>> GetAllAsync()
        {
            return await _dbContext.LeaveApprovalFlows
                .Where(f => !f.Deleted)
                .ToListAsync();
        }

        public async Task<LeaveApprovalFlow?> GetByIdAsync(int id)
        {
            return await _dbContext.LeaveApprovalFlows
                .FirstOrDefaultAsync(f => f.Ind == id && !f.Deleted);
        }

        public async Task<bool> UpdateAsync(int id, LeaveApprovalFlow updatedFlow)
        {
            var existing = await _dbContext.LeaveApprovalFlows.FirstOrDefaultAsync(f => f.Ind == id && !f.Deleted);
            if (existing != null)
                return false;


            existing.OnayTuru = updatedFlow.OnayTuru;
            existing.OSAdi = updatedFlow.OSAdi;
            existing.OSAciklama = updatedFlow.OSAciklama;
            existing.FirmaInd = updatedFlow.FirmaInd;
            existing.SubeInd = updatedFlow.SubeInd;
            existing.Y1Ind = updatedFlow.Y1Ind;
            existing.Y2Ind = updatedFlow.Y2Ind;
            existing.Y3Ind = updatedFlow.Y3Ind;
            existing.Y4Ind = updatedFlow.Y4Ind;
            existing.Y5Ind = updatedFlow.Y5Ind;
            existing.Y6Ind = updatedFlow.Y6Ind;
            existing.Locked = updatedFlow.Locked;
            existing.DegK = updatedFlow.DegK;
            existing.DegT = DateTime.Now;

            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
