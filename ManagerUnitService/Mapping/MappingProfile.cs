using AutoMapper;
using ManagerUnitService.DTOs;
using ManagerUnitService.Entities;

namespace ManagerUnitService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ManagerUnit, ManagerUnitDto>().ReverseMap();
            CreateMap<ManagerUnit, ManagerUnitCreateDto>().ReverseMap();
        }
    }
}
