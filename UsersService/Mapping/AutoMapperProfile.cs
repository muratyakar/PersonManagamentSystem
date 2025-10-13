using AutoMapper;
using UserService.Entities;
using UserService.Models;
using UserService.Utils;

namespace UserService.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<User, UserResponse>();
            CreateMap<UserRequest, User>();
            CreateMap<User, UserResponse>()
                .ForMember(dest => dest.Age, opt => opt.MapFrom(src => DateHelper.CalculateAge(src.BirthDate.Value)));
        }
    }
}
