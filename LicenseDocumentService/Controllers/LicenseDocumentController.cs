using LicenseDocumentService.DTOs;
using LicenseDocumentService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LicenseDocumentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicenseDocumentController : ControllerBase
    {
        private readonly ILicenseDocumentService _licenseService;

        public LicenseDocumentController(ILicenseDocumentService licenseService)
        {
            _licenseService = licenseService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _licenseService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _licenseService.GetByIdAsync(id);
            if (result == null)
                return NotFound();
            return Ok(result);
        }

        [HttpGet("personel/{personelId}")]
        public async Task<IActionResult> GetByPersonelId(int personelId)
        {
            var result = await _licenseService.GetByPersonelIdAsync(personelId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LicenseDocumentRequest request)
        {
            var result = await _licenseService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var success = await _licenseService.DeleteAsync(id);
            if (!success)
                return NotFound();
            return NoContent();
        }
    }
}
