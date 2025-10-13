using AutoMapper;
using OvertimeService.DTOs;
using OvertimeService.Entities;
using OvertimeService.Enums;

namespace OvertimeService.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<OvertimeRequest, Overtime>()
                .ForMember(dest => dest.Type, opt => opt.MapFrom(src => (OvertimeType)src.OvertimeType))
                .ForMember(dest => dest.TotalHours, opt => opt.Ignore())
                .ForMember(dest => dest.TotalMinutes, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            CreateMap<Overtime, OvertimeResponse>()
                .ForMember(dest => dest.OvertimeTypeName, opt => opt.MapFrom(src => src.Type.ToString()));
        }
    }
}
