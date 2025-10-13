using AutoMapper;
using PersonWorkScheduleService.DTOs;
using PersonWorkScheduleService.Entities;

namespace PersonWorkScheduleService.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<WorkSchedule, WorkScheduleResponse>();

            CreateMap<WorkScheduleRequest, WorkSchedule>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now));
        }
    }
}
