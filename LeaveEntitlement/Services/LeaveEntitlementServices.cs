using LeaveEntitlementService.Data;
using LeaveEntitlementService.Entities;
using LeaveEntitlementService.Models;
using LeaveEntitlementService.Services.Abstract;
using LeaveEntitlementService.Services.Helpers;
using Microsoft.EntityFrameworkCore;

namespace LeaveEntitlementService.Services
{
    public class LeaveEntitlementServices : LeaveBaseService<LeaveEntitlement>, ILeaveEntitlementService
    {
        private readonly LeaveEntitlementDbContext _context;
        private readonly IPersonServiceClient _personServiceClient;
        public LeaveEntitlementServices(LeaveEntitlementDbContext context, IPersonServiceClient personServiceClient) : base(context)
        {
            _context = context;
            _personServiceClient = personServiceClient;
        }

        public async Task<bool> ApproveEntitlementAsync(Guid id)
        {
            var entity = await _context.LeaveEntitlements.FindAsync(id);
            if (entity == null || entity.Deleted) return false; 

            entity.Onaylandi = true;
            entity.Reddedildi = false;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<LeaveEntitlementResponse> CreateAsync(LeaveEntitlementRequest request)
        {
            if (!await _personServiceClient.PersonExistsAsync(request.PersonelId))
                throw new Exception("Geçersiz personel ID");

            var entity = new LeaveEntitlement
            {
                PersonelId = request.PersonelId,
                HakedeSuresiGun = request.HakedeSuresiGun,
                HakedeSuresiSaat = request.HakedeSuresiSaat,
                HakedeSuresiDk = request.HakedeSuresiSaat,
                SonrakiHakEdisZamani = request.SonrakiHakEdisZamani,
                IzinTipi = request.IzinTipi,
                Aciklama = request.Aciklama,
                Onaylandi = false,
                Reddedildi = false,
                Deleted = false
            };

            _context.LeaveEntitlements.Add(entity);
            await _context.SaveChangesAsync();

            return MapToResponse(entity);

        }

        public async Task<List<LeaveEntitlementResponse>> FilterByDateRangeAsync(DateTime start, DateTime end)
        {
            var list = await _context.LeaveEntitlements
                .Where(x => x.SonrakiHakEdisZamani >= start && x.SonrakiHakEdisZamani <= end)
                .ToListAsync();

            return list.Select(MapToResponse).ToList();
        }

        public async Task<List<LeaveEntitlementResponse>> GetHistoryByPersonIdAsync(int personId)
        {
            var list = await _context.LeaveEntitlements
                .Where(x => x.PersonelId == personId)
                .OrderByDescending(x => x.SonrakiHakEdisZamani)
                .ToListAsync();

            return list.Select(MapToResponse).ToList(); 
        }

        public async Task<LeaveEntitlementResponse?> GetNextEntitlementAsync(int personId)
        {
            var entity = await _context.LeaveEntitlements
                .Where(x => x.PersonelId == personId && !x.Deleted && x.SonrakiHakEdisZamani > DateTime.Now)
                .OrderBy(x => x.SonrakiHakEdisZamani)
                .FirstOrDefaultAsync();

            return entity != null ? MapToResponse(entity) : null;
        }

        public async Task<LeaveEntitlementStatsResponse> GetSummaryStatsAsync()
        {
            var total = await _context.LeaveEntitlements.CountAsync();
            var approved = await _context.LeaveEntitlements.CountAsync(x => x.Onaylandi);
            var rejected = await _context.LeaveEntitlements.CountAsync(x => x.Reddedildi);
            var pending = total - approved - rejected;

            return new LeaveEntitlementStatsResponse
            {
                TotalEntitlements = total,
                ApprovedCount = approved,
                RejectedCount = rejected,
                PendingCount = pending
            };
        }

        public async Task<List<LeaveEntitlementResponse>> GetUpcomingEntitlementsAsync(int days)
        {
            var until = DateTime.Now.AddDays(days);

            var list = await _context.LeaveEntitlements
                .Where(x => !x.Deleted && x.SonrakiHakEdisZamani <= until && x.SonrakiHakEdisZamani > DateTime.Now)
                .ToListAsync();

            return list.Select(MapToResponse).ToList();
        }

        public async Task<LeaveEntitlementUsedResponse> GetUsedEntitlementsByPersonAsync(int personId)
        {
            var entitlements = await _context.LeaveEntitlements
                .Where(x => x.PersonelId == personId && !x.Deleted)
                .ToListAsync();

            return new LeaveEntitlementUsedResponse
            {
                PersonelId = personId,
                TotalGun = entitlements.Sum(x => x.HakedeSuresiGun),
                TotalSaat = entitlements.Sum(x => x.HakedeSuresiSaat),
                TotalDakika = entitlements.Sum(x => x.HakedeSuresiDk),
                EntitlementCount = entitlements.Count()
            };
        }

        public async Task<bool> RejectEntitlementAsync(Guid id)
        {
            var entity = await _context.LeaveEntitlements.FindAsync(id);
            if(entity == null || entity.Deleted) return false;

            entity.Onaylandi = false;
            entity.Reddedildi = true;
            await _context.SaveChangesAsync();
            return true;
        }


        private LeaveEntitlementResponse MapToResponse(LeaveEntitlement x)
        {
            return new LeaveEntitlementResponse
            {
                Ind = x.Ind,
                PersonelId = x.PersonelId,
                HakedeSuresiGun = x.HakedeSuresiGun,
                HakedeSuresiSaat = x.HakedeSuresiSaat,
                HakedeSuresiDk = x.HakedeSuresiDk,
                SonrakiHakEdisZamani = x.SonrakiHakEdisZamani,
                IzinTipi = x.IzinTipi,
                Aciklama = x.Aciklama,
                Onaylandi = x.Onaylandi,
                Reddedildi = x.Reddedildi
            };
        }
    }
}