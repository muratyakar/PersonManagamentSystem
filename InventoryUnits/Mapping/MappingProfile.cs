using AutoMapper;
using InventoryUnit.Entities;
using InventoryUnit.Models;
using InventoryUnit.Repositories.Concrete;

namespace InventoryUnit.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<InventoryUnits, InventoryUnitRepository>().ReverseMap();
            CreateMap<InventoryUnitRequest, InventoryUnits>();
        }
    }
}
