using LanguageSkillService.DTOs;
using LanguageSkillService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LanguageSkillService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LanguageSkillController : ControllerBase
    {
        private readonly ILanguageSkillService _service;

        public LanguageSkillController(ILanguageSkillService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("person/{personId}")]
        public async Task<IActionResult> GetByPersonId(int personId)
        {
            var result = await _service.GetByPersonIdAsync(personId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LanguageSkillCreateDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LanguageSkillCreateDto dto)
        {
            var updated = await _service.UpdateAsync(id, dto);
            if(!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            if(!deleted) return NotFound();
            return NoContent();
        }
    }
}
