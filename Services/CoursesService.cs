using apbd_cw8_git_s33418.Data;
using apbd_cw8_git_s33418.DTOs;
using Microsoft.EntityFrameworkCore;

namespace apbd_cw8_git_s33418.Services
{
    public class CoursesService : ICoursesService
    {
        private readonly UniversityTasksDbContext _context;

        public CoursesService(UniversityTasksDbContext context)
        {
            _context = context;
        }

        public async Task<List<CourseDTO>> GetActiveCoursesAsync()
        {
            return await _context.Courses
                .Where(c => c.IsActive)
                .AsNoTracking()
                .Select(c => new CourseDTO
                {
                    Id = c.CourseId,
                    Code = c.Code,
                    Name = c.Name,
                    Credits = c.Credits,
                    AssignmentCount = c.Assignments.Count
                })
                .ToListAsync();
        }

        public async Task<CourseDTO?> GetCourseByIdAsync(int id)
        {
            return await _context.Courses
                .Where(c => c.CourseId == id)
                .AsNoTracking()
                .Select(c => new CourseDTO
                {
                    Id = c.CourseId,
                    Code = c.Code,
                    Name = c.Name,
                    Credits = c.Credits,
                    AssignmentCount = c.Assignments.Count
                })
                .FirstOrDefaultAsync();
        }
    }
}
