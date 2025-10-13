using AutoMapper;
using DepartmentUnitService.Entities;
using DepartmentUnitService.Models;

namespace DepartmentUnitService.Mapping
{
    public class DepartmentUnitProfile  :Profile
    {
        public DepartmentUnitProfile()
        {
            CreateMap<DepartmentUnitRequest, DepartmentUnit>();

            CreateMap<DepartmentUnit, DepartmentUnitResponse>();
        }
    }
}
