using AutoMapper;
using DocumentDataService.Entities;
using DocumentDataService.Models;

namespace DocumentDataService.Mapping
{
    public class DocumentDataProfile : Profile
    {
        public DocumentDataProfile()
        {
            CreateMap<DocumentData, DocumentDataResponse>();

            CreateMap<DocumentDataRequest, DocumentData>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Deleted, opt => opt.Ignore());
        }
    }
}
