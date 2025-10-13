using LeaveDecisionService.Entities;
using LeaveDecisionService.Services.Abstract;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using System.Runtime.CompilerServices;

namespace LeaveDecisionService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LeaveDecisionController : ControllerBase
    {
        private readonly ILeaveDecisionService _decisionService;

        public LeaveDecisionController(ILeaveDecisionService decisionService)
        {
            _decisionService = decisionService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _decisionService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _decisionService.GetByIdAsync(id);
            if ( result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LeaveDecision decision)
        {
            var created = await _decisionService.CreateAsync(decision);
            return CreatedAtAction(nameof(GetById), new { id = created.Ind }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LeaveDecision updated)
        {
            var success = await _decisionService.UpdateAsync(id, updated);
            if (!success) return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _decisionService.DeleteAsync(id);
            if (!success) return NotFound();
            return NoContent();
        }

        /// <summary>
        /// Belirli bir personele ait kararları getirir.
        /// </summary>
        [HttpGet("person/{personId}")]
        public async Task<IActionResult> GetByPerson(int personId)
        {
            var result = await _decisionService.GetByPersonIdAsync(personId);
            return Ok(result);
        }

        /// <summary>
        /// Onay sürecinde bekleyen kararları getirir.
        /// </summary>
        [HttpGet("pending")]
        public async Task<IActionResult> GetPending()
        {
            var result = await _decisionService.GetPendingDecisionAsync();
            return Ok(result);
        }

        /// <summary>
        /// Onaylanmış kararları getirir.
        /// </summary>
        [HttpGet("approved")]
        public async Task<IActionResult> GetApproved()
        {
            var result = await _decisionService.GetApprovedDecisionAsync();
            return Ok(result);
        }

        /// <summary>
        /// Reddedilmiş kararları getirir.
        /// </summary>
        [HttpGet("rejected")]
        public async Task<IActionResult> GetRejected()
        {
            var result = await _decisionService.GetRejectedDecisionAsync();
            return Ok(result);
        }
    }
}
