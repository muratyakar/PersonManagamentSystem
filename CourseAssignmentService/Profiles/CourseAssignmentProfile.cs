using AutoMapper;
using CourseAssignmentService.Entities;
using CourseAssignmentService.Models;

namespace CourseAssignmentService.Profiles
{
    public class CourseAssignmentProfile : Profile
    {
        public CourseAssignmentProfile()
        {
            CreateMap<CourseAssignment, CourseAssignmentResponse>();
            CreateMap<CourseAssignmentRequest, CourseAssignment>();
        }
    }
}
