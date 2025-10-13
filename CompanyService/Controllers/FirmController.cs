using CompanyService.Models.Requests;
using CompanyService.Services.Abstract;
using CompanyService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompanyService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FirmController : ControllerBase
    {
        private readonly IFirmService _firmService;

        public FirmController(IFirmService firmService)
        {
            _firmService = firmService;
        }



        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _firmService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _firmService.GetByIdAsync(id);
            if (result == null)
                return NotFound($"No title found with ID {id}.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFirmRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid creation date.");

            var createdId = await _firmService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = createdId }, request);

        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CreateFirmRequest request)
        {
            var exists = await _firmService.GetByIdAsync(id);
            if (exists == null)
                return NotFound($"No title found with ID {id}.");

            await _firmService.UpdateAsync(id, request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var exists = await _firmService.GetByIdAsync(id);
            if (exists == null)
                return NotFound($"No title found with ID {id}.");

            await _firmService.DeleteAsync(id);
            return NoContent();
        }
    }
}
