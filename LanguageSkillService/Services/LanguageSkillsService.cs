using LanguageSkillService.DTOs;
using LanguageSkillService.Entities;
using LanguageSkillService.Repositories.Interfaces;
using LanguageSkillService.Services.Interfaces;

namespace LanguageSkillService.Services
{
    public class LanguageSkillsService : ILanguageSkillService
    {
        private readonly ILanguageSkillRepository _repository;

        public LanguageSkillsService(ILanguageSkillRepository repository)
        {
            _repository = repository;
        }

        public async Task<LanguageSkillResponseDto> CreateAsync(LanguageSkillCreateDto dto)
        {
            var entity = new LanguageSkill
            {
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId,
                DepartmentId = dto.DepartmentId,
                PersonId = dto.PersonId,
                LanguageId = dto.LanguageId,
                LanguageLevel = dto.LanguageLevel,
                Description = dto.Description,
                CreatedAt = DateTime.Now
            };

            var result = await _repository.CreateAsync(entity);
            return MapToResponse(result);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null || entity.Deleted) return false;
            
            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            return await _repository.UpdateAsync(id, entity);
        }

        public async Task<IEnumerable<LanguageSkillResponseDto>> GetAllAsync()
        {
            var data = await _repository.GetAllAsync();
            return data.Where(x => !x.Deleted).Select(MapToResponse).ToList();
        }

        public async Task<LanguageSkillResponseDto?> GetByIdAsync(int id)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null || entity.Deleted) return null;
            return MapToResponse(entity);
        }

        public async Task<IEnumerable<LanguageSkillResponseDto>> GetByPersonIdAsync(int personId)
        {
            var data = await _repository.GetByPersonIdAsync(personId);
            return data.Select(MapToResponse).ToList();
        }

        public async Task<bool> UpdateAsync(int id, LanguageSkillCreateDto dto)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity == null || entity.Deleted) return false;

            entity.CompanyId = dto.CompanyId;
            entity.BranchId = dto.BranchId;
            entity.DepartmentId = dto.DepartmentId;
            entity.PersonId = dto.PersonId;
            entity.LanguageId = dto.LanguageId;
            entity.LanguageLevel = dto.LanguageLevel;
            entity.Description = dto.Description;
            entity.UpdatedAt = DateTime.Now;

            return await _repository.UpdateAsync(id, entity);
        }



        private LanguageSkillResponseDto MapToResponse(LanguageSkill entity)
        {
            return new LanguageSkillResponseDto
            {
                Id = entity.Id,
                CompanyId = entity.CompanyId,
                BranchId = entity.BranchId,
                DepartmentId = entity.DepartmentId,
                PersonId = entity.PersonId,
                LanguageId = entity.LanguageId,
                LanguageLevel = entity.LanguageLevel,
                Description = entity.Description,
                CreatedAt = entity.CreatedAt,
                UpdatedAt = entity.UpdatedAt
            };
        }
    }
}
