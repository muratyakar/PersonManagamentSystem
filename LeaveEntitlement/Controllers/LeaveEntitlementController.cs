using LeaveEntitlementService.Models;
using LeaveEntitlementService.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LeaveEntitlementService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveEntitlementController : ControllerBase
    {
       private readonly ILeaveEntitlementService _leaveEntitlementService;

        public LeaveEntitlementController(ILeaveEntitlementService leaveEntitlementService)
        {
            _leaveEntitlementService = leaveEntitlementService;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeaveEntitlementRequest request)
        {
            try
            {
                var result = await _leaveEntitlementService.CreateAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { error = ex.Message });
            }
        }

        [HttpGet("person/{personId}/next")]
        public async Task<IActionResult> GetNextEntitlement(int personId)
        {
            var result = await _leaveEntitlementService.GetNextEntitlementAsync(personId);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpGet("person/{personId}/history")]
        public async Task<IActionResult> GetHistory(int personId)
        {
            var result = await _leaveEntitlementService.GetHistoryByPersonIdAsync(personId);
            return Ok(result);
        }

        [HttpGet("upcoming")]
        public async Task<IActionResult> GetUpComing([FromQuery] int days = 7)
        {
            var result = await _leaveEntitlementService.GetUpcomingEntitlementsAsync(days);
            return Ok(result);
        }

        [HttpGet("filter")]
        public async Task<IActionResult> FilterByDateRange([FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
        {
            var result = await _leaveEntitlementService.FilterByDateRangeAsync(startDate, endDate);
            return Ok(result);
        }

        [HttpPut("{id}/approve")]
        public async Task<IActionResult> Approve(Guid id)
        {
            var success = await _leaveEntitlementService.ApproveEntitlementAsync(id);
            return success ? Ok(success) : NotFound();
        }

        [HttpPut("{id}/reject")]
        public async Task<IActionResult> Reject(Guid id)
        {
            var success = await _leaveEntitlementService.RejectEntitlementAsync(id);
            return success ? Ok(success) : NotFound();
        }

        [HttpGet("stats/summary")]
        public async Task<IActionResult> GetStats()
        {
            var result = await _leaveEntitlementService.GetSummaryStatsAsync();
            return Ok(result);
        }

        [HttpGet("person/{personId}/used")]
        public async Task<IActionResult> GetUsedEntitlements(int personId)
        {
            var result = await _leaveEntitlementService.GetUsedEntitlementsByPersonAsync(personId);
            return Ok(result);
        }
    } 
}
