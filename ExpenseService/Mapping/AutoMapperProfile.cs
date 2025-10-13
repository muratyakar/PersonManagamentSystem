using AutoMapper;
using ExpenseService.Entities;
using ExpenseService.Models;

namespace ExpenseService.Mapping
{
    public class AutoMapperProfile : Profile
    {
        public AutoMapperProfile()
        {
            CreateMap<Expense, ExpenseResponse>()
                .ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.ReceipCount))
                .ForMember(dest => dest.DepartmentId, opt => opt.MapFrom(src => src.UnitId));

            CreateMap<ExpenseRequest, Expense>()
                 .ForMember(dest => dest.ReceipCount, opt => opt.MapFrom(src => src.Quantity))
                 .ForMember(dest => dest.UnitId, opt => opt.MapFrom(src => src.DepartmentId));
        }
    }
}
