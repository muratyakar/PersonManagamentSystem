using DebitService.Models;
using DebitService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DebitService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DebitController : ControllerBase
    {
        private readonly IDebitService _debitService;

        public DebitController(IDebitService debitService)
        {
            _debitService = debitService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _debitService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _debitService.GetByIdAsync(id);
            if(result == null)
                return NotFound("Kayıt bulunamadı");
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DebitRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _debitService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _debitService.DeleteAsync(id);
            if (!success)
                return NotFound("Silinecek kayıt bulunamadı.");

            return NoContent();
        }
    }
}
