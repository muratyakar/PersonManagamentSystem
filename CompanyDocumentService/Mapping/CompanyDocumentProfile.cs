using AutoMapper;
using CompanyDocumentService.Entities;
using CompanyDocumentService.Models;

namespace CompanyDocumentService.Mapping
{
    public class CompanyDocumentProfile : Profile
    {
        public CompanyDocumentProfile()
        {
            CreateMap<CompanyDocumentRequest, CompanyDocument>()
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => DateTime.Now))
                .ForMember(dest => dest.IsDeleted, opt => opt.MapFrom(_ => false));

            CreateMap<CompanyDocument, CompanyDocumentResponse>();
        }
    }
}
