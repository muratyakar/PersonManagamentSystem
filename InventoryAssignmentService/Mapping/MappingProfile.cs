using AutoMapper;
using InventoryAssignmentService.DTOs;
using InventoryAssignmentService.Entities;

namespace InventoryAssignmentService.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<InventoryAssignment, InventoryAssignmentDto>().ReverseMap();
            CreateMap<InventoryAssignment, InventoryAssignmentCreateDto>().ReverseMap();
        }
    }
}
