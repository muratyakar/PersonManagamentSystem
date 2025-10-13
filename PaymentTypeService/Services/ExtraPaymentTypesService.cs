using AutoMapper;
using Microsoft.EntityFrameworkCore;
using PaymentTypeService.Data;
using PaymentTypeService.Entities;
using PaymentTypeService.Models.Requests;
using PaymentTypeService.Models.Responses;
using PaymentTypeService.Services.Abstract;

namespace PaymentTypeService.Services
{
    public class ExtraPaymentTypesService : IExtraPaymentTypeService
    {
        private readonly PaymentDbContext _context;
        private readonly IMapper _mapper;

        public ExtraPaymentTypesService(PaymentDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<ExtraPaymentTypeResponse> CreateAsync(CreateExtraPaymentTypeRequest request)
        {
            var entity = _mapper.Map<ExtraPaymentType>(request);
            entity.CreatedAt = DateTime.Now;
            entity.IsDeleted = false;
            entity.IsLocked = false;

            _context.ExtraPaymentTypes.Add(entity);
            await _context.SaveChangesAsync();

            return _mapper.Map<ExtraPaymentTypeResponse>(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.ExtraPaymentTypes.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null)
                return false;

            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.Now;

            _context.ExtraPaymentTypes.Remove(entity);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<ExtraPaymentTypeResponse>> GetAllAsync()
        {
            var entities = await _context.ExtraPaymentTypes
                .Where(x => !x.IsDeleted)
                .ToListAsync();

            return _mapper.Map<List<ExtraPaymentTypeResponse>>(entities);
        }

        public async Task<ExtraPaymentTypeResponse?> GetByIdAsync(int id)
        {
            var entity = await _context.ExtraPaymentTypes
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);

            return entity == null ? null : _mapper.Map<ExtraPaymentTypeResponse>(entity);
        }

        public async Task<bool> UpdateAsync(int id, UpdateExtraPaymentTypeRequest request)
        {
            var entity = await _context.ExtraPaymentTypes.FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
            if (entity == null)
                return false;

            _mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.Now;

            _context.ExtraPaymentTypes.Update(entity);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
