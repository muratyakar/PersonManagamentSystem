using CourseAssignmentService.Data;
using CourseAssignmentService.Entities;
using CourseAssignmentService.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace CourseAssignmentService.Repositories
{
    public class CourseAssignmentRepository : ICourseAssignmentRepository
    {
        private readonly CourseAssignmentDbContext _context;

        public CourseAssignmentRepository(CourseAssignmentDbContext context)
        {
            _context = context;
        }

        public async Task<CourseAssignment> CreateAsync(CourseAssignment entity)
        {
            _context.CourseAssignments.Add(entity);
            await _context.SaveChangesAsync();
            return entity;
        }

        public async Task DeleteAsync(int id)
        {
            var item = await GetByIdAsync(id);
            if (item != null)
            {
                _context.CourseAssignments.Remove(item);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<CourseAssignment>> GetAllAsync()
        {
            return await _context.CourseAssignments.ToListAsync();
        }

        public async Task<CourseAssignment?> GetByIdAsync(int id)
        {
            return await _context.CourseAssignments.FindAsync(id);
        }

        public async Task<IEnumerable<CourseAssignment>> GetByPersonIdAsync(int personId)
        {
            return await _context.CourseAssignments
                .Where(x => x.PersonId == personId)
                .ToListAsync();
        }

        public async Task UpdateAsync(CourseAssignment entity)
        {
            _context.CourseAssignments.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}
