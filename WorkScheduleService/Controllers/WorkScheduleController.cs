using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WorkScheduleService.Models;
using WorkScheduleService.Services.Interfaces;

namespace WorkScheduleService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkScheduleController : ControllerBase
    {
        private readonly IWorkScheduleService _service;
        private readonly IValidator<WorkScheduleQueryRequest> _validator;

        public WorkScheduleController(IWorkScheduleService service, IValidator<WorkScheduleQueryRequest> validator)
        {
            _service = service;
            _validator = validator;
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

        [HttpPost("search")]
        public async Task<IActionResult> GetAllAsync([FromBody] WorkScheduleQueryRequest request)
        {
            var validationResult = await _validator.ValidateAsync(request);

            if (!validationResult.IsValid)
            {
                return BadRequest(validationResult.Errors);
            }

            var result = await _service.GetAllAsync(request);
            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] WorkScheduleRequest request)
        {
            await _service.AddAsync(request);
            return Ok("Work Schedule successfully created.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] WorkScheduleRequest request)
        {
            await _service.UpdateAsync(id, request);
            return Ok("Work Schedule successfully updated.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Work Schedule successfully deleted.");
        }
    }
}
