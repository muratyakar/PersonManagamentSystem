using AutoMapper;
using ExpenseCategoryService.Entities;
using ExpenseCategoryService.Models;

namespace ExpenseCategoryService.Mapping
{
    public class ExpenseCategoryMappingProfile : Profile
    {
        public ExpenseCategoryMappingProfile()
        {
            CreateMap<ExpenseCategory, ExpenseCategoryResponse>();

            CreateMap<ExpenseCategoryRequest, ExpenseCategoryResponse>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.CategoryName))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.CreatedAt))
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsLocked, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore());
        }
    }
}
