using AutoMapper;
using DebitService.Entities;
using DebitService.Models;

namespace DebitService.Mappings
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<DebitRequest, Debit>()
                .ForMember(dest => dest.Code, opt => opt.MapFrom(src => Guid.NewGuid()))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(_ => DateTime.Now));

            CreateMap<Debit, DebitResponse>();
        }
    }
}
