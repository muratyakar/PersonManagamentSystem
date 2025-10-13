using CityService.Models;
using CityService.Services.Interfaces;
using CityService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CityService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CityController : ControllerBase
    {
        private readonly ICityService _cityService;

        public CityController(ICityService cityService)
        {
            _cityService = cityService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var cities = await _cityService.GetAllAsync();
            return Ok(cities);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var city = await _cityService.GetByIdAsync(id);
            if (city == null)
                return NotFound();

            return Ok(city);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CityRequest request)
        {
            if (!StringHelper.IsValidLength(request.CityName, 100))
                return BadRequest("City name must be 100 characters or less.");

            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid creation date.");

            await _cityService.AddAsync(request);
            return Ok("City successfully created.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,  [FromBody] CityRequest request)
        {
            if (!StringHelper.IsValidLength(request.CityName, 100))
                return BadRequest("City name must be 100 characters or less.");

            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid creation date.");

            await _cityService.UpdateAsync(id, request);
            return Ok("City successfully updated.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _cityService.DeleteAsync(id);
            return Ok("City successfully deleted.");
        }
    }
}
