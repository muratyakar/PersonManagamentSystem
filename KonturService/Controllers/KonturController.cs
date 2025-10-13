using KonturService.Models;
using KonturService.Services.Abstract;
using KonturService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace KonturService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KonturController : ControllerBase
    {
        private readonly IKonturService _konturService;

        public KonturController(IKonturService konturService)
        {
            _konturService = konturService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _konturService.GetAllAsync();
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var kontur = await _konturService.GetByIdAsync(id);
            if (kontur == null)
                return NotFound();

            return Ok(kontur);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] KonturRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid creation date.");

            if (!StringHelper.IsValidLength(request.LongDescription, 100))
                return BadRequest("LongDescription exceeds maximum length.");

            request.LongDescription = StringHelper.TrimOrNull(request.LongDescription);

            var id = await _konturService.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = id }, request);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] KonturRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid updated date.");

            request.LongDescription = StringHelper.TrimOrNull(request.LongDescription);

            await _konturService.UpdateAsync(id, request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _konturService.DeleteAsync(id);
            return NoContent();
        }
    }
}
