using AutoMapper;
using SmsApprovalService.Entities;
using SmsApprovalService.Models;

namespace SmsApprovalService.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<SmsApproval, SmsApprovalRequest>().ReverseMap();
            CreateMap<SmsApproval, SmsApprovalResponse>().ReverseMap();
        }
    }
}
