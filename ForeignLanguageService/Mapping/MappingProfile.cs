using AutoMapper;
using ForeignLanguageService.Entities;
using ForeignLanguageService.Models;

namespace ForeignLanguageService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<ForeignLanguage, ForeignLanguageRequest>().ReverseMap();
            CreateMap<ForeignLanguage, ForeignLanguageResponse>().ReverseMap();
        }
    }
}
