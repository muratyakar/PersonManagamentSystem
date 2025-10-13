using AutoMapper;
using WorkScheduleService.Entities;
using WorkScheduleService.Models;

namespace WorkScheduleService.Mapping
{
    public class WorkScheduleProfile : Profile
    {
        public WorkScheduleProfile()
        {
            CreateMap<WorkSchedule, WorkScheduleResponse>().ReverseMap();
            CreateMap<WorkScheduleRequest, WorkSchedule>().ReverseMap();
        }
    }
}
