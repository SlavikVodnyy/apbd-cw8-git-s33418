using apbd_cw8_git_s33418.DTOs;
using apbd_cw8_git_s33418.Services;
using Microsoft.AspNetCore.Mvc;

namespace apbd_cw8_git_s33418.Controllers
{
    [ApiController]
    [Route("api/submissions")]
    public class SubmissionsController : ControllerBase
    {
        private readonly ISubmissionService _service;
        public SubmissionsController(ISubmissionService service)
        {
            _service = service;
        }
        [HttpPost]
        public async Task<ActionResult> CreateSubmission([FromBody] CreateSubmissionDto dto) 
        {
            if (dto == null)
            {
                return BadRequest("Empty body");
            }
           
            try
            {
                var result = await _service.PostSumbisionAsync(dto);
                if (result.Success)
                {
                    return Created();
                }
                else
                {
                    return BadRequest(result.Error);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }

        }

        [HttpPut("{idSubmission:int}/grade")]
        public async Task<ActionResult> GradeSubmission(int idSubmission, [FromBody] GradeSubmissionDto dto)
        {
            if (dto == null)
            {
                return BadRequest("Empty body");
            }

            var result = await _service.GradeSubmissionAsync(idSubmission, dto);
            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return NoContent();
        }

        [HttpDelete("{idSubmission:int}")]
        public async Task<ActionResult> DeleteSubmission(int idSubmission)
        {
            var result = await _service.DeleteSubmissionAsync(idSubmission);
            if (!result.Success)
            {
                return BadRequest(result.Error);
            }

            return NoContent();
        }
    }
}
