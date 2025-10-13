using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OvertimeService.DTOs;
using OvertimeService.Services.Abstract;

namespace OvertimeService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OvertimeController : ControllerBase
    {
        private readonly IOvertimeService _overtimeService;

        public OvertimeController(IOvertimeService overtimeService)
        {
            _overtimeService = overtimeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _overtimeService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _overtimeService.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("personel/{personelId}")]
        public async Task<IActionResult> GetByPersonelId(int personelId)
        {
            var result = await _overtimeService.GetByPersonelIdAsync(personelId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] OvertimeRequest request)
        {
            var result = await _overtimeService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _overtimeService.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }

        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingApprovals()
        {
            var result = await _overtimeService.GetPendingApprovalsAsync();
            return Ok(result);
        }

        [HttpGet("personel/{personelId}/summary")]
        public async Task<IActionResult> GetPersonelSummary(int personelId)
        {
            var result = await _overtimeService.GetPersonelSummaryAsync(personelId);
            return Ok(result);
        }
    }
}
