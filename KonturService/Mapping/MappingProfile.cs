using AutoMapper;
using KonturService.Entities;
using KonturService.Models;

namespace KonturService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Kontur, KonturResponse>().ReverseMap();
            CreateMap<Kontur, KonturRequest>().ReverseMap();
        }
    }
}
