using AutoMapper;
using SmsSettingsService.DTOs;
using SmsSettingsService.Entities;

namespace SmsSettingsService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<SmsSetting, SmsSettingDto>().ReverseMap();
            CreateMap<SmsSetting, SmsSettingCreateDto>().ReverseMap();
        }
    }
}
