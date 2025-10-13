using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SalaryService.Entities;
using SalaryService.Services.Abstract;

namespace SalaryService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalaryController : ControllerBase
    {
        private readonly ISalaryService _salaryService;

        public SalaryController(ISalaryService salaryService)
        {
            _salaryService = salaryService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _salaryService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _salaryService.GetByIdAsync(id);
            return result != null ? Ok(result) : NotFound();
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<IActionResult> GetByEmployeeId(int employeeId)
        {
            var result = await _salaryService.GetByEmployeeIdAsync(employeeId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Salary salary)
        {
            var result = await _salaryService.CreateAsync(salary);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Salary salary)
        {
            var success = await _salaryService.UpdateAsync(id, salary);
            return success ? Ok(success) : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _salaryService.DeleteAsync(id);
            return success ? Ok(success) : NotFound();
        }
    }
}
