using AutoMapper;
using TaskService.DTOs;
using TaskService.Repositories.Interfaces;
using TaskService.Services.Interfaces;

namespace TaskService.Services.Implementations
{
    public class TasksService : ITaskService
    {
        private readonly IGenericRepository<Task> _repository;
        private readonly IMapper _mapper;

        public TasksService(IGenericRepository<Task> repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public async Task<List<TaskDto>> GetAllAsync()
        {
            var tasks = await _repository.GetAllAsync();
            return _mapper.Map<List<TaskDto>>(tasks);
        }

        public async Task<TaskDto?> GetByIdAsync(int id)
        {
            var task = await _repository.GetByIdAsync(id);
            return _mapper.Map<TaskDto>(task);
        }

        public async Task<int> AddAsync(TaskCreateDto dto)
        {
            var task = _mapper.Map<Task>(dto);
            await _repository.AddAsync(task);
            return task.Id;
        }

        public async Task UpdateAsync(int id, TaskCreateDto dto)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return;

            _mapper.Map(dto, existing);
            await _repository.UpdateAsync(existing);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }
    }
}
