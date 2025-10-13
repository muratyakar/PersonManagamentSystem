using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmsService.Models;
using SmsService.Services.Interfaces;
using SmsService.Utils;

namespace SmsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmsController : ControllerBase
    {
        private readonly ISmsService _smsService;
        
        public SmsController(ISmsService smsService)
        {
            _smsService = smsService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _smsService.GetAllAsync();
            return Ok(result);
        }
        
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _smsService.GetByIdAsync(id);
            return result == null ? NotFound() : Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] SmsRequest request)
        {
            if (!DateHelper.IsValidDate(request.SmsSentTime))
                return BadRequest("SmsSentTime is valid");

            request.MessageContent = StringHelper.TrimOrNull(request.MessageContent);
            request.TrackingCode = StringHelper.TrimOrNull(request.TrackingCode);

            await _smsService.AddAsync(request);
            return Ok("SMS record added successfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SmsRequest request)
        {
            if (!DateHelper.IsValidDate(request.SmsSentTime))
                return BadRequest("SmsSentTime is valid");

            request.MessageContent = StringHelper.TrimOrNull(request.MessageContent);
            request.TrackingCode = StringHelper.TrimOrNull(request.TrackingCode);

            await _smsService.UpdateAsync(id, request);
            return Ok("SMS record updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _smsService.DeleteAsync(id);
            return Ok("SMS record deleted successfully.");
        }
    }
}
