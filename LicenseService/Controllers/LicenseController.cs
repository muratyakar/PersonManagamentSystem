using AutoMapper;
using LicenseService.Models;
using LicenseService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LicenseService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LicenseController : ControllerBase
    {
        private readonly ILicenseService _licenseService;
        private readonly IMapper _mapper;

        public LicenseController(ILicenseService licenseService, IMapper mapper)
        {
            _licenseService = licenseService;
            _mapper = mapper;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _licenseService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _licenseService.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Add([FromBody] LicenseRequest request)
        {
            var createdLicense = await _licenseService.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = createdLicense.Id }, createdLicense);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LicenseRequest request)
        {
            var updated = await _licenseService.UpdateAsync(id, request);
            if (!updated)
                return NotFound();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _licenseService.DeleteAsync(id);
            if (!deleted)
                return NotFound();

            return NoContent();
        }
    }
}
