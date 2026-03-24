// ═══════════════════════════════════════════════════════════
// Api/Controllers/CoursesController.cs
// ═══════════════════════════════════════════════════════════
using Microsoft.AspNetCore.Mvc;
using XpressLearn.Application.Services;
using XpressLearn.Core.DTOs;
using XpressLearn.Core.DTOs.UserDtos.Requests;
using XpressLearn.Core.Interfaces;

namespace XpressLearn.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        private readonly ICourseService _service;
        public CoursesController(ICourseService service) => _service = service;

        /// <summary>Get paginated list of all courses.</summary>
        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var result = await _service.GetAllAsync(page, pageSize);
            return Ok(result);
        }

        /// <summary>Get a single course by ID.</summary>
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }

        /// <summary>Get all course categories.</summary>
        [HttpGet("categories")]
        public async Task<IActionResult> GetCategories()
        {
            var result = await _service.GetCategoriesAsync();
            return Ok(result);
        }

        /// <summary>
        /// Create a new course. Send as multipart/form-data.
        /// 
        /// Form fields:
        ///   title           (string, required)
        ///   description     (string, optional)
        ///   categoryId      (int, required)
        ///   instructorId    (int, required)
        ///   price           (decimal, required)
        ///   durationMinutes (int, required)
        ///   status          (0=Draft, 1=Published, 2=Archived)
        ///   thumbnail       (file, optional – image)
        ///   resourceFile    (file, optional – pdf/zip/etc)
        /// </summary>
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            [FromForm] CreateCourseRequest request,
            IFormFile? thumbnail,
            IFormFile? resourceFile)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _service.CreateAsync(request, thumbnail, resourceFile);
            return result.Success
                ? StatusCode(201, result)
                : BadRequest(result);
        }

        /// <summary>
        /// Update an existing course. Send as multipart/form-data.
        /// Only include fields you want to change. Files are optional.
        /// </summary>
        [HttpPut("{id:int}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            [FromForm] UpdateCourseRequest request,
            IFormFile? thumbnail,
            IFormFile? resourceFile)
        {
            var result = await _service.UpdateAsync(id, request, thumbnail, resourceFile);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        /// <summary>Delete a course by ID.</summary>
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _service.DeleteAsync(id);
            return result.Success ? Ok(result) : NotFound(result);
        }
    }
}