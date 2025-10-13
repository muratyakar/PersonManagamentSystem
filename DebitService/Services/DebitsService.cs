using AutoMapper;
using DebitService.Data;
using DebitService.Entities;
using DebitService.Models;
using DebitService.Services.Interfaces;
using DebitService.Utils;
using Microsoft.EntityFrameworkCore;

namespace DebitService.Services
{
    public class DebitsService : IDebitService
    {
        private readonly DebitDbContext _context;
        private readonly IMapper _mapper;

        public DebitsService(DebitDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<DebitResponse> CreateAsync(DebitRequest request)
        {
            if (!DateHelper.IsValidDate(request.Date))
            {
                throw new ArgumentException("Tarih geçersiz.");
            }


            if (DateHelper.IsFutureDate(request.Date))
            {
                throw new ArgumentException("Tarih gelecekte olamaz.");
            }

            var debit = _mapper.Map<Debit>(request);
            await _context.Debits.AddAsync(debit);
            await _context.SaveChangesAsync();

            return _mapper.Map<DebitResponse>(debit);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var debit = await _context.Debits.FindAsync(id);
            if (debit == null || debit.Deleted) return false;
            
            debit.Deleted = true;
            _context.Debits.Update(debit);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<List<DebitResponse>> GetAllAsync()
        {
            var debits = await _context.Debits
                .ToListAsync();
            return  _mapper.Map<List<DebitResponse>>(debits);
        }

        public async Task<DebitResponse?> GetByIdAsync(int id)
        {
            var debit = await _context.Debits.FindAsync(id);
            return debit == null ? null : _mapper.Map<DebitResponse>(debit);
        }
    }
}
