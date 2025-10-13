using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PaymentTypeService.Models.Requests;
using PaymentTypeService.Services.Abstract;

namespace PaymentTypeService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExtraPaymentTypeController : ControllerBase
    {
        private readonly IExtraPaymentTypeService _service;

        public ExtraPaymentTypeController(IExtraPaymentTypeService service)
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
                return NotFound();
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateExtraPaymentTypeRequest request)
        {
            var result = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody]  UpdateExtraPaymentTypeRequest request)
        {
            var success = await _service.UpdateAsync(id, request);
            if (!success)
                return NotFound();

            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _service.DeleteAsync(id);
            if (!success)
                return NotFound();
            return NoContent();
        }
    }
}
