using AutoMapper;
using LoginsService.Core.DTO;
using LoginsService.Core.Entities;

namespace LoginsService.Mappings
{
    public class LoginMappingProfile : Profile
    {
        public LoginMappingProfile()
        {
            CreateMap<LoginRecord, LoginRecordDto>().ReverseMap();
        }
    }
}
