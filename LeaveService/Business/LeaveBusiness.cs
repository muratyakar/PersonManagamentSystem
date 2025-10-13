using AutoMapper;
using LeaveService.Entities;
using LeaveService.Models;
using LeaveService.Repositories;
using LeaveService.Services;
using LeaveService.Services.Abstract;
using LeaveService.Services.Extensions;

namespace LeaveService.Business
{
    public class LeaveBusiness : ILeaveBusiness
    {
        private readonly ILeaveRepository _leaveRepository;
        private readonly IMapper _mapper;
        private readonly LeaveTypeBase _leaveTypeService;

        public LeaveBusiness(ILeaveRepository leaveRepository, IMapper mapper, LeaveTypeBase leaveTypeService)
        {
            _leaveRepository = leaveRepository;
            _mapper = mapper;
            _leaveTypeService = leaveTypeService;
        }

        public async Task<IEnumerable<LeaveResponse>> GetAllAsync()
        {
            var leaves = await _leaveRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<LeaveResponse>>(leaves);
        }

        public async Task<LeaveResponse?> GetLeaveByIdAsync(int id)
        {
            var leave = await _leaveRepository.GetLeaveByIdAsync(id);
            if (leave == null)
                return null;

            var leaveTypeDetails = _leaveTypeService.GetLeaveTypeDetails();
            var detail = leaveTypeDetails.FirstOrDefault(d => d.LeaveType == (LeaveTypeEnum)leave.IzinTipi);

            var allowedDays = detail?.DefaultDays ?? 0;
            var endDate = leave.IzinBasZamani.AddDays(allowedDays);

            return new LeaveResponse
            {
                Id = leave.Id,
                LeaveType = detail?.LeaveType.GetDisplayName(),
                AllowedDays = allowedDays,
                StartDate = leave.IzinBasZamani,
                EndDate = endDate,
                Description = detail?.Description
            };
        }

        public async Task<IEnumerable<LeaveResponse>> GetLeavesByPersonelIdAsync(int personelId)
        {
            var leaves = await _leaveRepository.GetByPersonelIdAsync(personelId);
            var leaveTypeDetails = _leaveTypeService.GetLeaveTypeDetails();

            if (!leaves.Any())
                throw new KeyNotFoundException("Bu personel için sayfa bulunamadı.");

            var result = leaves.Select(leave =>
            {
                var detail = leaveTypeDetails.FirstOrDefault(d => d.LeaveType == (LeaveTypeEnum)leave.IzinTipi);

                var startDate = leave.IzinBasZamani;
                int allowedDays = detail?.DefaultDays ?? 0;

                var endDate = startDate.AddDays(allowedDays);

                return new LeaveResponse
                {
                    Id = leave.Id,
                    LeaveType = detail?.LeaveType.GetDisplayName(),
                    AllowedDays = allowedDays,
                    StartDate = startDate,
                    EndDate = endDate,
                    Description = detail?.Description
                };
            });

            return result;
        }

        public async Task<List<LeaveResponse>> GetPagedLeavesAsync(int page, int pageSize)
        {
            if (page < 1 || pageSize < 1)
                throw new ArgumentException("Sayfa numarası ve sayfa boyutu 1'den küçük olamaz.");

            int skip = (page - 1) * pageSize;
            Console.WriteLine($"Business: Page={page}, PageSize={pageSize}, Skip={skip}");
            
            var leaves = await _leaveRepository.GetPaginatedLeavesAsync(skip, pageSize);
            Console.WriteLine($"Business: Retrieved {leaves.Count} leaves from repository");
            
            var leaveTypeDetails = _leaveTypeService.GetLeaveTypeDetails();

            var result = leaves.Select(leave =>
            {
                var detail = leaveTypeDetails.FirstOrDefault(d => d.LeaveType == (LeaveTypeEnum)leave.IzinTipi);

                var startDate = leave.IzinBasZamani;
                int allowedDays = detail?.DefaultDays ?? 0;
                var endDate = startDate.AddDays(allowedDays);

                return new LeaveResponse
                {
                    Id = leave.Id,
                    LeaveType = detail?.LeaveType.GetDisplayName(),
                    AllowedDays = allowedDays,
                    StartDate = startDate,
                    EndDate = endDate,
                    Description = detail?.Description
                };
            }).ToList();

            Console.WriteLine($"Business: Returning {result.Count} mapped leaves");
            return result;
        }

        public async Task<int> GetTotalCountAsync()
        {
            return await _leaveRepository.GetTotalLeaveCountAsync();
        }

        public async Task<bool> DeleteLeaveAsync(int id)
        {
            return await _leaveRepository.DeleteLeaveAsync(id);
        }

        public async Task<int> DeleteLeavesByPersonelIdAsync(int personelId)
        {
            return await _leaveRepository.DeleteLeavesByPersonelIdAsync(personelId);
        }
    }
}
