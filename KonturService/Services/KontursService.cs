using AutoMapper;
using KonturService.Entities;
using KonturService.Models;
using KonturService.Repositories.Concrete;
using KonturService.Services.Abstract;
using Microsoft.AspNetCore.Mvc;
using System.Net.WebSockets;

namespace KonturService.Services
{
    public class KontursService : IKonturService
    {
        private readonly KonturRepository _konturRepository;
        private readonly IMapper _mapper;

        public KontursService(KonturRepository konturRepository, IMapper mapper)
        {
            _konturRepository = konturRepository;
            _mapper = mapper;
        }

        public async Task<int> AddAsync(KonturRequest request)
        {
            var entity = _mapper.Map<Kontur>(request);
            entity.CreatedAt = DateTime.Now;
            entity.IsDeleted = false;
            entity.IsLocked = false;

            await _konturRepository.AddAsync(entity);
            return entity.Id;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _konturRepository.GetByIdAsync(id);
            if (entity == null) return;

            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _konturRepository.DeleteAsync(entity);
        }

        public async Task<List<KonturResponse>> GetAllAsync()
        {
            var entities = await _konturRepository.GetAllAsync();
            return _mapper.Map<List<KonturResponse>>(entities);
        }

        public async Task<KonturResponse?> GetByIdAsync(int id)
        {
            var entity = await _konturRepository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<KonturResponse>(entity);
        }

        public async Task UpdateAsync(int id, KonturRequest request)
        {
            var entity = await _konturRepository.GetByIdAsync(id);
            if (entity == null) return;

            _mapper.Map(request, entity);
            entity.UpdatedAt = DateTime.Now;

            await _konturRepository.UpdateAsync(entity);
        }
    }
}
