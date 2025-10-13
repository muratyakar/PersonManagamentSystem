using LeaveApprovalService.Entities;
using LeaveApprovalService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.InteropServices;

namespace LeaveApprovalService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveApprovalFlowController : ControllerBase
    {
        private readonly ILeaveApprovalFlowService _approvalFlowService;

        public LeaveApprovalFlowController(ILeaveApprovalFlowService approvalFlowService)
        {
            _approvalFlowService = approvalFlowService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _approvalFlowService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _approvalFlowService.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeaveApprovalFlow flow)
        {
            var result = await _approvalFlowService.CreateAsync(flow);
            return CreatedAtAction(nameof(GetById), new { id = result.Ind }, result);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LeaveApprovalFlow updatedFlow)
        {
            var success = await _approvalFlowService.UpdateAsync(id, updatedFlow);
            return success ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _approvalFlowService.DeleteAsync(id);
            return success ? NoContent() : NotFound();
        }
    }
}
