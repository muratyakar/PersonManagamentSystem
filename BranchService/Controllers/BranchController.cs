using BranchService.Models;
using BranchService.Services.Interfaces;
using BranchService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace BranchService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class BranchController : ControllerBase
    {
        private readonly IBranchService _branchService;

        public BranchController(IBranchService branchService)
        {
            _branchService = branchService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _branchService.GetAllAsync();
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _branchService.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] BranchRequest request)
        {
            if (!StringHelper.IsValidLength(request.BranchName, 100))
                return BadRequest("Branch name is too long or empty.");

            request.BranchName = request.BranchName;
            await _branchService.AddAsync(request);
            return Ok();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id,  [FromBody] BranchRequest request)
        {
            if (!StringHelper.IsValidLength(request.BranchName, 100))
                return BadRequest("Branch name is too long or empty.");

            request.BranchName = request.BranchName;
            await _branchService.UpdateAsync(id, request);
            return NoContent();
        }


        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _branchService.DeleteAsync(id);
            return NoContent();
        }
    }
}
