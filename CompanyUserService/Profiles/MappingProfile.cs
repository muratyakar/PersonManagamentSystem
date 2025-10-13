using AutoMapper;
using CompanyUserService.DTOs;
using CompanyUserService.Entities;

namespace CompanyUserService.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CompanyUser, CompanyUserDto>().ReverseMap();
            CreateMap<CompanyUserCreateDto, CompanyUser>().ReverseMap();
        }
    }
}
