using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmsApprovalService.Models;
using SmsApprovalService.Services.Interfaces;
using SmsApprovalService.Utils;

namespace SmsApprovalService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmsApprovalController : ControllerBase
    {
        private readonly ISmsApprovalService _smsApprovalService;

        public SmsApprovalController(ISmsApprovalService smsApprovalService)
        {
            _smsApprovalService = smsApprovalService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _smsApprovalService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _smsApprovalService.GetByIdAsync(id);
            if (result == null)
                return NotFound("Approval record not found.");
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SmsApprovalRequest request)
        {
            if (!ValidationHelper.IsValidPhoneNumber(request.PhoneNumber))
                return BadRequest("Phone number format is invalid.");

            if (!ValidationHelper.IsValidApprovalCode(request.ApprovalCode))
                return BadRequest("Approval code must be 6-digit number.");

            await _smsApprovalService.AddAsync(request);
            return Ok("Sms approval record created successfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SmsApprovalRequest request)
        {
            await _smsApprovalService.UpdateAsync(id, request);
            return Ok("Sms approval record updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _smsApprovalService.DeleteAsync(id);
            return Ok("Sms approval record deleted successfully.");
        }
    }
}
