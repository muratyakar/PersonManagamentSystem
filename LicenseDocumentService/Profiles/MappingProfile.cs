using AutoMapper;
using LicenseDocumentService.DTOs;
using LicenseDocumentService.Entities;

namespace LicenseDocumentService.Profiles
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<LicenseDocumentRequest, LicenseDocument>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.Deleted, opt => opt.MapFrom(_ => false))
                .ForMember(dest => dest.Locked, opt => opt.MapFrom(_ => false));

            CreateMap<LicenseDocument, LicenseDocumentResponse>();
        }
    }
}
