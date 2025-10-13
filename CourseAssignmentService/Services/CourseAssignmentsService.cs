using AutoMapper;
using CourseAssignmentService.Entities;
using CourseAssignmentService.Models;
using CourseAssignmentService.Repositories.Interfaces;
using CourseAssignmentService.Services.Interfaces;

namespace CourseAssignmentService.Services
{
    public class CourseAssignmentsService : ICourseAssignmentService
    {
        private readonly ICourseAssignmentRepository _repository;
        private readonly IMapper _mapper;

        public CourseAssignmentsService(ICourseAssignmentRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<CourseAssignmentResponse> CreateAsync(CourseAssignmentRequest request)
        {
            var entity = _mapper.Map<CourseAssignment>(request);
            var result = await _repository.CreateAsync(entity);
            return _mapper.Map<CourseAssignmentResponse>(result);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CourseAssignmentResponse>> GetAllAsync()
        {
            var list = await _repository.GetAllAsync();
            return _mapper.Map<IEnumerable<CourseAssignmentResponse>>(list);
        }

        public async Task<CourseAssignmentResponse?> GetByIdAsync(int id)
        {
            var result = await _repository.GetByIdAsync(id);
            return result != null ? _mapper.Map<CourseAssignmentResponse>(result) : null;
        }

        public async Task<IEnumerable<CourseAssignmentResponse>> GetByPersonIdAsync(int personId)
        {
            var list = await _repository.GetByPersonIdAsync(personId);
            return _mapper.Map<IEnumerable<CourseAssignmentResponse>>(list);
        }

        public async Task UpdateAsync(int id, CourseAssignmentRequest request)
        {
            var entity = await _repository.GetByIdAsync(id);
            if (entity != null)
            {
                _mapper.Map(request, entity);
                await _repository.UpdateAsync(entity);
            }
        }
    }
}
