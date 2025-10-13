using DriverLicenseService.Entities;
using DriverLicenseService.Repositories.Interfaces;
using DriverLicenseService.Services.Abstract;

namespace DriverLicenseService.Services
{
    public class DriverLicensesService : IDriverLicenseService
    {
        private readonly IGenericRepository<DriverLicense> _repository;

        public DriverLicensesService(IGenericRepository<DriverLicense> repository)
        {
            _repository = repository;
        }


        public async Task<DriverLicense> CreateAsync(DriverLicense entity)
        {
            entity.CreatedAt = DateTime.Now;
            await _repository.AddAsync(entity);
            await _repository.SaveChangeAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null || existing.Deleted)
                return false;

            existing.Deleted = true;
            existing.UpdatedAt = DateTime.Now;

            _repository.Update(existing);
            await _repository.SaveChangeAsync();
            return true;
        }

        public async Task<IEnumerable<DriverLicense>> GetAllAsync()
        {
            return await _repository.FindAsync(x => !x.Deleted);
        }

        public async Task<DriverLicense?> GetByIdAsync(int id)
        {
            var record = await _repository.GetByIdAsync(id);
            return (record != null && !record.Deleted) ? record : null;
        }

        public async Task<IEnumerable<DriverLicense>> GetByPersonIdAsync(int personId)
        {
            return await _repository.FindAsync(x => x.PersonId == personId && !x.Deleted);
        }

        public async Task<bool> UpdateAsync(int id, DriverLicense entity)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null || existing.Deleted)
                return false;

            existing.CompanyId = entity.CompanyId;
            existing.BranchId = entity.BranchId;
            existing.DepartmentId = entity.DepartmentId;
            existing.PersonId = entity.PersonId;
            existing.LicenseClass = entity.LicenseClass;
            existing.IssueDate = entity.IssueDate;
            existing.ExpiryDate = entity.ExpiryDate;
            existing.Description = entity.Description;
            existing.Locked = entity.Locked;
            existing.UpdatedAt = DateTime.Now;
            existing.UpdatedBy = entity.UpdatedBy;

            _repository.Update(existing);
            await _repository.SaveChangeAsync();
            return true;
        }
    }
}
