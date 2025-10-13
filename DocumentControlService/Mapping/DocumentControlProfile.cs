using AutoMapper;
using DocumentControlService.Dtos;
using DocumentControlService.Entities;

namespace DocumentControlService.Mapping
{
    public class DocumentControlProfile : Profile
    {
        public DocumentControlProfile()
        {
            CreateMap<DocumentControlCreateRequest, DocumentControl>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(src => false))
                .ForMember(dest => dest.IsLocked, opt => opt.MapFrom(src => false));

            CreateMap<DocumentControlUpdateRequest, DocumentControl>()
                .ForMember(dest => dest.UpdatedAt, opt => opt.MapFrom(src => DateTime.Now));

            CreateMap<DocumentControl, DocumentControlResponse>();
        }
    }
}
