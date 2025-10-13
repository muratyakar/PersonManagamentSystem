using AutoMapper;
using CompanyService.Entities;
using CompanyService.Models.Requests;
using CompanyService.Models.Responses;

namespace CompanyService.Mapping
{
    public class FirmMappingProfile : Profile
    {
        public FirmMappingProfile()
        {
            CreateMap<Firm, FirmResponse>();

            CreateMap<CreateFirmRequest, Firm>();

            CreateMap<FirmResponse, Firm>();
        }
    }
}
