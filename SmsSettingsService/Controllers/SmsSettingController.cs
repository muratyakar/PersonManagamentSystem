using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmsSettingsService.DTOs;
using SmsSettingsService.Services.Interfaces;

namespace SmsSettingsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmsSettingController : ControllerBase
    {
        private readonly ISmsSettingService _service;

        public SmsSettingController(ISmsSettingService service)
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
                return NotFound(new { status = 404, message = "Sms setting not found." });

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SmsSettingCreateDto dto)
        {
            await _service.AddAsync(dto);
            return Ok(new { status = 200, message = "Sms setting created successfully." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SmsSettingCreateDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok(new { status = 200, message = "Sms setting updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { status = 200, message = "Sms setting deleted successfully." });
        }
    }
}
