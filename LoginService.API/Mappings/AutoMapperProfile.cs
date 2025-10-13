using AutoMapper;
using LoginService.Entities;
using LoginService.Models;

namespace LoginService.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<LoginRequest, Login>();
            CreateMap<Login, LoginResponse>();
        }
    }
}
