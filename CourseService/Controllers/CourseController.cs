using CourseService.Models;
using CourseService.Repositories.Interfaces;
using CourseService.Services.Interfaces;
using CourseService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CourseController : ControllerBase
    {
        private readonly ICourseService _courseService;

        public CourseController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _courseService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _courseService.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CourseRequest request)
        {
            request.CourseName = StringHelper.TrimOrNull(request.CourseName);
            request.Description = StringHelper.TrimOrNull(request.Description);

            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid created date.");

            var id = await _courseService.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = id }, request);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,  [FromBody] CourseRequest request)
        {
            request.CourseName = StringHelper.TrimOrNull(request.CourseName);
            request.Description = StringHelper.TrimOrNull(request.Description);

            await _courseService.UpdateAsync(id, request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _courseService.DeleteAsync(id);
            return NoContent();
        }
    } 
}
