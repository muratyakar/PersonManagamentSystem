using CourseService.Data;
using CourseService.Entities;
using CourseService.Repositories.Interfaces;

namespace CourseService.Repositories
{
    public class CourseRepository : BaseRepository<Course>, ICourseRepository
    {
        public CourseRepository(ApplicationDbContext context) : base(context)
        {
        }
    }
}
