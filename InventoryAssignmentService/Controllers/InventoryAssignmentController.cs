using InventoryAssignmentService.DTOs;
using InventoryAssignmentService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryAssignmentService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class InventoryAssignmentController : ControllerBase
    {
        private readonly IInventoryAssignmentService _service;

        public InventoryAssignmentController(IInventoryAssignmentService service)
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
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] InventoryAssignmentCreateDto dto)
        {
            await _service.AddAsync(dto);
            return Ok(new { message = "Created successfully." });
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] InventoryAssignmentCreateDto dto)
        {
            await _service.UpdateAsync(id, dto);
            return Ok(new { message = "Updated successfully." });
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok(new { message = "Deleted successfully." });
        }
    }
}
