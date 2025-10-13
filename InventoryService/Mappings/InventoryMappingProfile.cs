using AutoMapper;
using InventoryService.Entities;
using InventoryService.Models.Requests;
using InventoryService.Models.Responses;

namespace InventoryService.Mappings
{
    public class InventoryMappingProfile : Profile
    {
        public InventoryMappingProfile()
        {
            CreateMap<Inventory, InventoryResponse>();
            CreateMap<InventoryCreateRequest, Inventory>();
        }
    }
}
