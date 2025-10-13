using AutoMapper;
using FcmTokenService.Entities;
using FcmTokenService.Models;

namespace FcmTokenService.Mappings
{
    public class FcmTokenMapping : Profile
    {
        public FcmTokenMapping()
        {
            CreateMap<FcmToken, FcmTokenResponse>();

            CreateMap<FcmTokenRequest, FcmToken>();
        }
    }
}
