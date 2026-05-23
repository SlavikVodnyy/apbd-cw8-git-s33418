using apbd_cw8_git_s33418.DTOs;

namespace apbd_cw8_git_s33418.Services
{
    public interface ICoursesService
    {
        Task<List<CourseDTO>> GetActiveCoursesAsync();
        Task<CourseDTO?> GetCourseByIdAsync(int id);
    }
}
