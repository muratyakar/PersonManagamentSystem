using AutoMapper;
using DocumentApprovalService.Entities;
using DocumentApprovalService.Models;

namespace DocumentApprovalService.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<DocumentApproval, DocumentApprovalResponse>();
            CreateMap<DocumentApprovalRequest, DocumentApproval>();
        }
    }
}
