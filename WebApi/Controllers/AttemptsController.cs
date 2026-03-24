using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using XpressLearn.Application.Services;
using XpressLearn.Core.DTOs.UserDtos.Requests;

namespace WebApi.Controllers
{

    [ApiController]
    [Route("api/[controller]")]
    public class AttemptsController : ControllerBase
    {
        private readonly IAttemptService _service;
        public AttemptsController(IAttemptService service) => _service = service;

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
            => Ok(await _service.GetAllAsync(page, pageSize));

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpGet("user/{userId:int}")]
        public async Task<IActionResult> GetByUser(int userId)
            => Ok(await _service.GetByUserAsync(userId));

        [HttpGet("course/{courseId:int}")]
        public async Task<IActionResult> GetByCourse(int courseId)
            => Ok(await _service.GetByCourseAsync(courseId));

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAttemptRequest request)
        {
            var result = await _service.CreateAsync(request);
            return result.Success ? StatusCode(201, result) : BadRequest(result);
        }

        [HttpPatch("{id:int}/progress")]
        public async Task<IActionResult> UpdateProgress(int id, [FromBody] UpdateAttemptRequest request)
        {
            var result = await _service.UpdateProgressAsync(id, request);
            return result.Success ? Ok(result) : NotFound(result);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }

}
