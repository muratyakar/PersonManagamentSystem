using ExpenseReceiptService.Models.Requests;
using ExpenseReceiptService.Services.Interfaces;
using ExpenseReceiptService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseReceiptService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseReceiptController : ControllerBase
    {
        private readonly IExpenseReceiptService _expenseReceiptService;

        public ExpenseReceiptController(IExpenseReceiptService expenseReceiptService)
        {
            _expenseReceiptService = expenseReceiptService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _expenseReceiptService.GetAllAsync();
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _expenseReceiptService.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExpenseReceiptRequest request)
        {
            if (!DateHelper.IsValidDate(request.ReceiptDate))
                return BadRequest("Invalid receipt date.");

            request.Description = StringHelper.TrimOrNull(request.Description);

            await _expenseReceiptService.AddAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = request.ExpenseTypeId }, request);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseReceiptRequest request)
        {
            if (!DateHelper.IsValidDate(request.ReceiptDate))
                return BadRequest("Invalid receipt date.");

            request.Description = StringHelper.TrimOrNull(request.Description);

            await _expenseReceiptService.UpdateAsync(id, request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _expenseReceiptService.DeleteAsync(id);
            return NoContent();
        }
    }
}
