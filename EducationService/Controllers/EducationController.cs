using EducationService.Entities;
using EducationService.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace EducationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EducationController : ControllerBase
    {
        private readonly IEducationService _educationService;

        public EducationController(IEducationService educationService)
        {
            _educationService = educationService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _educationService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _educationService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Education model)
        {
            var created = await _educationService.CreateAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Ind }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Education model)
        {
            var success = await _educationService.UpdateAsync(id, model);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _educationService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpGet("seviye/{seviye}")]
        public async Task<IActionResult> GetBySeviye(int seviye)
        {
            var result = await _educationService.GetBySeviyeAsync(seviye);
            return Ok(result);
        }

        [HttpGet("personel/{personelId}")]
        public async Task<IActionResult> GetByPersonel(int personelId)
        {
            var result = await _educationService.GetByPersonelIdAsync(personelId);
            return Ok(result);
        }

        [HttpGet("aktif")]
        public async Task<IActionResult> GetActive()
        {
            var result = await _educationService.GetActiveAsync();
            return Ok(result);
        }
    }
}
