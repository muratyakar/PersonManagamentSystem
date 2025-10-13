using SalaryService.Entities;
using SalaryService.Repositories.Interfaces;
using SalaryService.Services.Abstract;

namespace SalaryService.Services
{
    public class SalarysService : ISalaryService
    {
        private readonly IGenericRepository<Salary> _repository;

        public SalarysService(IGenericRepository<Salary> repository)
        {
            _repository = repository;
        }


        public async Task<Salary> CreateAsync(Salary entity)
        {
            var created = await _repository.CreateAsync(entity);
            await _repository.SaveChangesAsync();
            return created;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing != null) return false;

            existing.IsDeleted = true;
            existing.UpdatedAt = DateTime.Now;

            await _repository.UpdateAsync(existing);
            return await _repository.SaveChangesAsync();
        }

        public async Task<List<Salary>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<List<Salary>> GetByEmployeeIdAsync(int employeeId)
        {
            return await _repository.FindAsync(s => s.EmployeeId == employeeId && !s.IsDeleted);
        }

        public async Task<Salary?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<bool> UpdateAsync(int id, Salary entity)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            existing.CompanyId = entity.CompanyId;
            existing.BranchId = entity.BranchId;
            existing.DepartmentId = entity.DepartmentId;
            existing.EmployeeId = entity.EmployeeId;
            existing.MinumumWage = entity.MinumumWage;
            existing.SalaryType = entity.SalaryType;
            existing.Amount = entity.Amount;
            existing.Currency = entity.Currency;
            existing.PaymentPeriod = entity.PaymentPeriod;
            existing.ValidFrom = entity.ValidFrom;
            existing.ValidTo = entity.ValidTo;
            existing.Description = entity.Description;
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = entity.UpdatedBy;
            existing.IsLocked = entity.IsLocked;
            existing.IsApproved = entity.IsApproved;
            existing.IsRejected = entity.IsRejected;
            existing.ApprovalCode = entity.ApprovalCode;
            existing.ApprovalNote = entity.ApprovalNote;
            existing.ApprovalProcessId = entity.ApprovalProcessId;

            await _repository.UpdateAsync(existing);
            return await _repository.SaveChangesAsync();
        }
    }
}
