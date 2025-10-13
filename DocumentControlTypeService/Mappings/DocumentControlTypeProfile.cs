using AutoMapper;
using DocumentControlTypeService.Entities;
using DocumentControlTypeService.Models;

namespace DocumentControlTypeService.Mappings
{
    public class DocumentControlTypeProfile : Profile
    {
        public DocumentControlTypeProfile()
        {
            CreateMap<DocumentControlTypeRequest, DocumentControlType>();

            CreateMap<DocumentControlType, DocumentControlTypeResponse>();
        }
    }
}
