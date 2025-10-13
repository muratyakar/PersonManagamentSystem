using AutoMapper;
using CourseService.Entities;
using CourseService.Models;

namespace CourseService.Mappings
{
    public class MappingProfile  : Profile
    {
        public MappingProfile()
        {
            CreateMap<Course, CourseResponse>().ReverseMap();
            CreateMap<CourseRequest, Course>();
        }
    }
}
