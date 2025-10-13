using AutoMapper;
using PaymentTypeService.Entities;
using PaymentTypeService.Models.Requests;
using PaymentTypeService.Models.Responses;

namespace PaymentTypeService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<CreateExtraPaymentTypeRequest, ExtraPaymentType>();

            CreateMap<UpdateExtraPaymentTypeRequest, ExtraPaymentType>();

            CreateMap<ExtraPaymentType, ExtraPaymentTypeResponse>();
        }
    }
}
