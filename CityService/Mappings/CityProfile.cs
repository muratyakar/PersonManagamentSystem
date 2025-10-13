using AutoMapper;
using CityService.Entities;
using CityService.Models;

namespace CityService.Mappings
{
    public class CityProfile : Profile
    {
        public CityProfile()
        {
            CreateMap<City, CityRequest>().ReverseMap();
            CreateMap<City, CityResponse>().ReverseMap();
        }
    }
}
