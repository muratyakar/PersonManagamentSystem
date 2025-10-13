using ExpenseCategoryService.Models;
using ExpenseCategoryService.Services.Interfaces;
using ExpenseCategoryService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseCategoryService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ExpenseCategoryController : ControllerBase
    {
        private readonly IExpenseCategoryService _expenseCategoryService;

        public ExpenseCategoryController(IExpenseCategoryService expenseCategoryService)
        {
            _expenseCategoryService = expenseCategoryService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _expenseCategoryService.GetAllAsync();
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _expenseCategoryService.GetByIdAsync(id);
            if (result == null)
                return NotFound("Expense category not found.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ExpenseCategoryRequest request)
        {
            if (!StringHelper.IsValidLength(request.CategoryName, 100))
                return BadRequest("Category name is required and must be 100 characters or less.");

            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid creation date.");

            request.CategoryName = StringHelper.TrimOrNull(request.CategoryName);

            await _expenseCategoryService.AddAsync(request);
            return Ok("Expense category added succcessfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ExpenseCategoryRequest request)
        {
            if (!StringHelper.IsValidLength(request.CategoryName, 100))
                return BadRequest("Category name is required and must be 100 characters or less.");

            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid creation date.");

            request.CategoryName = StringHelper.TrimOrNull(request.CategoryName);

            await _expenseCategoryService.UpdateAsync(id, request);
            return Ok("Expense category updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id) 
        {
            await _expenseCategoryService.DeleteAsync(id);
            return Ok("Expense category deleted successfully.");
        }
    }
}
