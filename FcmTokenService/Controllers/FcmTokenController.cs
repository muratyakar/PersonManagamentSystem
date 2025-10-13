using FcmTokenService.Models;
using FcmTokenService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace FcmTokenService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FcmTokenController : ControllerBase
    {
        private readonly IFcmTokenService _service;

        public FcmTokenController(IFcmTokenService service)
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
                return NotFound("Belirtilen ID ile token bulunamadı.");
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] FcmTokenRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPost]
        public IActionResult CreateAsync([FromBody] FcmTokenRequest request)
        {
            var result = _service.Create(request);
            return Ok(result);
        }


        [HttpGet("personel/{personelId}")]
        public async Task<IActionResult> GetByPersonelId(int personelId)
        {
            var result = await _service.GetPersonelIdAsync(personelId);
            return Ok(result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] FcmTokenRequest request)
        {
            var success = await _service.UpdateAsync(id, request);
            if (!success)
                return NotFound("Güncellenecek token bulunamadı.");
               return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound("Silinecek token bulunamadı.");
            return NoContent();
        }
    }
}
