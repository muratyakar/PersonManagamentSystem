using LeaveDecisionService.Data;
using LeaveDecisionService.Entities;
using LeaveDecisionService.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace LeaveDecisionService.Services
{
    public class LeaveDecisionsService : ILeaveDecisionService
    {
        private readonly LeaveDecisionDbContext _dbContext;

        public LeaveDecisionsService(LeaveDecisionDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<LeaveDecision> CreateAsync(LeaveDecision decision)
        {
            decision.KayT = DateTime.Now;
            _dbContext.LeaveDecisions.Add(decision);
            await _dbContext.SaveChangesAsync();
            return decision;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _dbContext.LeaveDecisions.FirstOrDefaultAsync(x => x.Ind == id && !x.Deleted);
            if (existing == null) return false;
            
            existing.Deleted = true;
            existing.DegT = DateTime.Now;

            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<LeaveDecision>> GetAllAsync()
        {
            return await _dbContext.LeaveDecisions
                .Where(x => !x.Deleted)
                .ToListAsync();
        }

        public async Task<List<LeaveDecision>> GetApprovedDecisionAsync()
        {
            return await _dbContext.LeaveDecisions
                .Where(x => x.Onaylandi && !x.Deleted)
                .ToListAsync();
        }

        public async Task<LeaveDecision?> GetByIdAsync(int id)
        {
            return await _dbContext.LeaveDecisions
                .FirstOrDefaultAsync(x => x.Ind == id && !x.Deleted);
        }

        public async Task<List<LeaveDecision>> GetByPersonIdAsync(int personId)
        {
            return await _dbContext.LeaveDecisions
                .Where(x => x.PersonelInd == personId && !x.Deleted)
                .ToListAsync();
        }

        public async Task<List<LeaveDecision>> GetPendingDecisionAsync()
        {
            return await _dbContext.LeaveDecisions
                .Where(x => !x.Deleted && !x.Onaylandi && !x.Reddedildi)
                .ToListAsync();
        }

        public async Task<List<LeaveDecision>> GetRejectedDecisionAsync()
        {
            return await _dbContext.LeaveDecisions
                .Where(x => x.Reddedildi && !x.Deleted)
                .ToListAsync();
        }

        public async Task<bool> UpdateAsync(int id, LeaveDecision updatedDecision)
        {
            var existing = await _dbContext.LeaveDecisions.FirstOrDefaultAsync(x => x.Ind == id && !x.Deleted);
            if (existing == null) return false;

            existing.PozisyonTipi = updatedDecision.PozisyonTipi;
            existing.FirmaInd = updatedDecision.FirmaInd;
            existing.SubeInd = updatedDecision.SubeInd;
            existing.BirimInd = updatedDecision.BirimInd;
            existing.PersonelInd = updatedDecision.PersonelInd;
            existing.YoneticiInd = updatedDecision.YoneticiInd;
            existing.GorevId = updatedDecision.GorevId;
            existing.CalismaTarihi = updatedDecision.CalismaTarihi;
            existing.PozisyonBasTarihi = updatedDecision.PozisyonBasTarihi;
            existing.PozisyonBitTarihi = updatedDecision.PozisyonBitTarihi;
            existing.PozisyonSuresi = updatedDecision.PozisyonSuresi;
            existing.PozisyonSuresiSaat = updatedDecision.PozisyonSuresiSaat;
            existing.PozisyonSuresiDakika = updatedDecision.PozisyonSuresiDakika;
            existing.OnaySureciInd = updatedDecision.OnaySureciInd;
            existing.OnayAsamasi = updatedDecision.OnayAsamasi;
            existing.OnayMetni = updatedDecision.OnayMetni;
            existing.Onaylandi = updatedDecision.Onaylandi;
            existing.Reddedildi = updatedDecision.Reddedildi;
            existing.Siralama = updatedDecision.Siralama;
            existing.Locked = updatedDecision.Locked;
            existing.DegK = updatedDecision.DegK;
            existing.DegT = DateTime.Now;

            await _dbContext.SaveChangesAsync();
            return true;
        }
    }
}
