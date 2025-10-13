using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonWorkScheduleService.DTOs;
using PersonWorkScheduleService.Services.Interfaces;

namespace PersonWorkScheduleService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkScheduleController : ControllerBase
    {
        private readonly IWorkScheduleService _service;

        public WorkScheduleController(IWorkScheduleService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<ActionResult<List<WorkScheduleResponse>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<WorkScheduleResponse>> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<WorkScheduleResponse>> Create(WorkScheduleRequest request)
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if(!success)
                return NotFound();
            return NoContent();
        }

        [HttpGet("personel/{personelId}")]
        public async Task<ActionResult<List<WorkScheduleResponse>>> GetByPersonelId(int personelId)
        {
            var result = await _service.GetByPersonelIdAsync(personelId);
            return Ok(result);
        }
    }
}
