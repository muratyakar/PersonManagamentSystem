using EducationService.Data;
using EducationService.Entities;
using EducationService.Repositories.Abstract;
using EducationService.Services.Abstract;
using Microsoft.EntityFrameworkCore;

namespace EducationService.Services
{
    public class EducationsService : IEducationService
    {
        private readonly IEducationRepository _educationRepository;

        public EducationsService(IEducationRepository educationRepository)
        {
            _educationRepository = educationRepository;
        }


        public async Task<Education> CreateAsync(Education entity)
        {
            await _educationRepository.AddAsync(entity);
            await _educationRepository.SaveChangeAsync();
            return entity;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _educationRepository.GetByIdAsync(id);
            if (existing == null) return false;

            _educationRepository.DeleteAsync(existing);
            await _educationRepository.SaveChangeAsync();
            return true;
        }

        public async Task<List<Education>> GetActiveAsync()
        {
            return await _educationRepository.GetActiveAsync();
        }

        public async Task<List<Education>> GetAllAsync() => await _educationRepository.GetAllAsync();

        public async Task<Education> GetByIdAsync(int id) => await _educationRepository.GetByIdAsync(id);
        

        public async Task<List<Education>> GetByPersonelIdAsync(int personelId)
        {
            return await _educationRepository.GetByPersonelIdAsync(personelId);
        }

        public async Task<List<Education>> GetBySeviyeAsync(int seviye)
        {
            return await _educationRepository.GetBySeviyeAsync(seviye);
        }

        public async Task<bool> UpdateAsync(int id, Education entity)
        {
            var existing = await _educationRepository.GetByIdAsync(id);
            if (existing == null) return false;

            existing.KurumAdi = entity.KurumAdi;
            existing.Seviyesi = entity.Seviyesi;
            existing.KayitTarihi = entity.KayitTarihi;
            existing.MezuniyetTarihi = entity.MezuniyetTarihi;
            existing.Aciklama = entity.Aciklama;

            _educationRepository.UpdateAsync(existing);
            await _educationRepository.SaveChangeAsync();
            return true;
        }
    }
}
