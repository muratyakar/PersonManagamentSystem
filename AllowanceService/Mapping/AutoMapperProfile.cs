using AllowanceService.Entities;
using AllowanceService.Models;
using AutoMapper;

namespace AllowanceService.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Allowance, AllowanceResponse>();
            CreateMap<AllowanceRequest, Allowance>();
        }
    }
}
