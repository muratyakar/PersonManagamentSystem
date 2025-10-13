using AutoMapper;
using SmsDetailService.Entities;
using SmsDetailService.Models;

namespace SmsDetailService.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<SmsDetail, SmsDetailResponse>();
            CreateMap<SmsDetailRequest, SmsDetail>();
        }
    }
}
