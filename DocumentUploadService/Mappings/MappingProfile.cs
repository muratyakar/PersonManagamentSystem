using AutoMapper;
using DocumentUploadService.Entities;
using DocumentUploadService.Models;

namespace DocumentUploadService.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<DocumentUpload, DocumentUploadResponse>();
            CreateMap<DocumentUploadRequest, DocumentUpload>();
        }
    }
}
