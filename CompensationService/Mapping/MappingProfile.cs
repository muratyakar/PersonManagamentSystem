using AutoMapper;
using CompensationService.Entities;
using CompensationService.Models;

namespace CompensationService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CompensationRequest, Compensation>();
            CreateMap<Compensation, CompensationResponse>();
        }
    }
}
