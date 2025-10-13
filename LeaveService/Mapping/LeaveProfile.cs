using AutoMapper;
using LeaveService.Entities;
using LeaveService.Models;
using LeaveService.Services.Extensions;

namespace LeaveService.Mapping
{
    public class LeaveProfile : Profile
    {
        public LeaveProfile()
        {
            CreateMap<LeaveRequest, Leave>()
               .ForMember(dest => dest.PersonelInd, opt => opt.MapFrom(src => src.PersoneInd))
               .ForMember(dest => dest.IzinTipi, opt => opt.MapFrom(src => (int)src.IzinTipi))
               .ForMember(dest => dest.IzinBasZamani, opt => opt.MapFrom(src => src.IzinBasZamani))
               .ForMember(dest => dest.IzinAdresi, opt => opt.MapFrom(src => src.IzinAdresi))
               .ForMember(dest => dest.DigerAciklama, opt => opt.MapFrom(src => src.DigerAciklama))
               
               .ForMember(dest => dest.KayT, opt => opt.MapFrom(src => DateTime.Now))
               .ForMember(dest => dest.Deleted, opt => opt.MapFrom(src => false))
               .ForMember(dest => dest.Locked, opt => opt.MapFrom(src => false));


            CreateMap<Leave, LeaveResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.LeaveType, opt => opt.MapFrom(src => ((LeaveTypeEnum)src.IzinTipi).GetDisplayName()))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.DigerAciklama))
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.IzinBasZamani))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.IzinBitZamani))
                .ForMember(dest => dest.AllowedDays, opt => opt.MapFrom(src => src.IzinSuresi));


            CreateMap<LeaveTypeDetail, LeaveResponse>()
                .ForMember(dest => dest.LeaveType, opt => opt.MapFrom(src => src.LeaveType.GetDisplayName()))
                .ForMember(dest => dest.AllowedDays, opt => opt.MapFrom(src => src.DefaultDays))
                 .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => src.IzinBasZamani))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => src.IzinBitZamani))
                .ForMember(dest => dest.Description, opt => opt.MapFrom(src => src.Description));
        }
    }
}
