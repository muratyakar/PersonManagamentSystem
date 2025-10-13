using DriverLicenseService.Entities;
using DriverLicenseService.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DriverLicenseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DriverLicenseController : ControllerBase
    {
        private readonly IDriverLicenseService _service;

        public DriverLicenseController(IDriverLicenseService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var records = await _service.GetAllAsync();
            return Ok(records);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var record = await _service.GetByIdAsync(id);
            return record != null ? Ok(record) : NotFound();
        }

        [HttpGet("person/{personId}")]
        public async Task<IActionResult> GetByPersonId(int personId)
        {
            var records = await _service.GetByIdAsync(personId);
            return Ok(records);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DriverLicense model)
        {
            var created = await _service.CreateAsync(model);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DriverLicense model)
        {
            var success = await _service.UpdateAsync(id, model);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
