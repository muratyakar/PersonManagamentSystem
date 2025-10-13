using CompensationService.Models;
using CompensationService.Services.Interfaces;
using CompensationService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CompensationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CompensationController : ControllerBase
    {
        private readonly ICompensationService _compensationService;

        public CompensationController(ICompensationService compensationService)
        {
            _compensationService = compensationService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var data = await _compensationService.GetAllAsync();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _compensationService.GetByIdAsync(id);
            if (result == null)
                return NotFound($"Compensation with ID {id} was not found.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CompensationRequest request)
        {
            if (!DateHelper.IsValidDate(request.CompensationDate))
                return BadRequest("CompensationDate is invalid.");

            request.Description = StringHelper.TrimOrNull(request.Description);
            request.ApprovalText = StringHelper.TrimOrNull(request.ApprovalText);

            await _compensationService.CreateAsync(request);
            return Ok("Compensation record has been successfully.");
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] CompensationRequest request)
        {
            if (!DateHelper.IsValidDate(request.CompensationDate))
                return BadRequest("CompensationDate is invalid.");

            request.Description = StringHelper.TrimOrNull(request.Description);
            request.ApprovalText = StringHelper.TrimOrNull(request.ApprovalText);

            var result = await _compensationService.UpdateAsync(id, request);
            if (result == null)
                return NotFound($"Compensation with ID {id} was not found.");

            return Ok("Compensation record has been updated.");
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var result = await _compensationService.DeleteAsync(id);
            if (!result)
                return NotFound($"Compensation with ID {id} was not found.");

            return Ok("Compensation record has been deleted.");
        }
    }
}
