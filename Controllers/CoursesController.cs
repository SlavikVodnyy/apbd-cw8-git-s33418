using Microsoft.AspNetCore.Mvc;
using apbd_cw8_git_s33418.Services;
using apbd_cw8_git_s33418.DTOs;

namespace apbd_cw8_git_s33418.Controllers
{
    [ApiController]
    [Route("api/courses")]
    public class CoursesController : ControllerBase
    {
        private readonly ICoursesService _service;

        public CoursesController(ICoursesService service)
        {
            _service = service;
        }
        [HttpGet]
        public async Task<ActionResult<List<CourseDTO>>> GetActiveCourses()
        {
            var courses = await _service.GetActiveCoursesAsync();
            return Ok(courses);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<CourseDTO>> GetCourseById(int id)
        {
            var result = await _service.GetCourseByIdAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
        
    }
}
