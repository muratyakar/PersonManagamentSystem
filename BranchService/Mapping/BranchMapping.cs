using AutoMapper;
using BranchService.Entities;
using BranchService.Models;

namespace BranchService.Mapping
{
    public class BranchMapping : Profile
    {
        public BranchMapping()
        {
            CreateMap<Branch, BranchRequest>().ReverseMap();
            CreateMap<Branch, BranchResponse>().ReverseMap();
        }
    }
}
