using AutoMapper;
using LicenseService.Entities;
using LicenseService.Models;

namespace LicenseService.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<License, LicenseResponse>();
            CreateMap<LicenseRequest, License>();
        }
    }
}
