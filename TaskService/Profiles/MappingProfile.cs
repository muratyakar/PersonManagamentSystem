using AutoMapper;
using TaskService.DTOs;
using Task = TaskService.Entities.Task;

namespace TaskService.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Task, TaskDto>().ReverseMap();
            CreateMap<TaskCreateDto, Task>().ReverseMap();
        }
    }
}
