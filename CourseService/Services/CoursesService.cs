using AutoMapper;
using CourseService.Entities;
using CourseService.Models;
using CourseService.Repositories.Interfaces;
using CourseService.Services.Interfaces;

namespace CourseService.Services
{
    public class CoursesService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;
        private readonly IMapper _mapper;

        public CoursesService(ICourseRepository courseRepository, IMapper mapper)
        {
            _courseRepository = courseRepository;
            _mapper = mapper;
        }

        public async Task<int> AddAsync(CourseRequest request)
        {
            var entity = _mapper.Map<Course>(request);
            entity.CreatedAt = DateTime.Now;
            entity.Deleted = false;

            await _courseRepository.AddAsync(entity);
            return entity.Id;
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _courseRepository.GetByIdAsync(id);
            if (entity == null || entity.Deleted) return;

            entity.Deleted = true;
            entity.UpdatedAt = DateTime.Now;

            await _courseRepository.DeleteAsync(id);
        }

        public async Task<List<CourseResponse>> GetAllAsync()
        {
            var entities = await _courseRepository.GetAllAsync();
            return _mapper.Map<List<CourseResponse>>(entities);
        }

        public async Task<CourseResponse?> GetByIdAsync(int id)
        {
            var entity = await _courseRepository.GetByIdAsync(id);
            return entity == null ? null : _mapper.Map<CourseResponse>(entity);
        }

        public async Task UpdateAsync(int id, CourseRequest request)
        {
            var entity = await _courseRepository.GetByIdAsync(id);
            if (entity == null || entity.Deleted) return;

            entity.CourseName = request.CourseName;
            entity.Description = request.Description;
            entity.UpdatedAt = DateTime.Now;

            await _courseRepository.UpdateAsync(entity);
        }
    }
}
