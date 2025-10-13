using AutoMapper;
using SmsService.Entities;
using SmsService.Models;

namespace SmsService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Sms, SmsRequest>().ReverseMap();
            CreateMap<Sms, SmsResponse>();
        }
    }
}
