using apbd_cw8_git_s33418.DTOs;
using apbd_cw8_git_s33418.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_cw8_git_s33418.Controllers
{
    [ApiController]
    [Route("api/students")]
    public class StudentsController : ControllerBase
    {
        private readonly IStudentService _service;
        public StudentsController(IStudentService service)
        {
            _service = service;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentDashBoardDto>> GetStudentAsync(int id)
        {
            var result = await _service.GetStudentByIdAsync(id);
            if (result == null)
            {
                return NotFound();
            }
            return Ok(result);
        }
    }
}
