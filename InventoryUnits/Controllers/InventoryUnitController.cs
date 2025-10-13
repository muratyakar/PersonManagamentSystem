using InventoryUnit.Models;
using InventoryUnit.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryUnit.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryUnitController : ControllerBase
    {
        private readonly IInventoryUnitService _service;

        public InventoryUnitController(IInventoryUnitService service)
        {
            _service = service;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll() =>
            Ok(await _service.GetAllAsync());

        [HttpGet("{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var unit = await _service.GetByIdAsync(id);
            return unit == null ? NotFound() : Ok(unit);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InventoryUnitRequest request)
        {
            await _service.AddAsync(request);
            return Created("", request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InventoryUnitRequest request)
        {
            var updated = await _service.UpdateAsync(id, request);
            return updated ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}
