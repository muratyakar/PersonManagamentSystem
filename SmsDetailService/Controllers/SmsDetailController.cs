using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SmsDetailService.Models;
using SmsDetailService.Services.Interfaces;
using SmsDetailService.Utils;

namespace SmsDetailService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SmsDetailController : ControllerBase
    {
        private readonly ISmsDetailService _smsDetailService;

        public SmsDetailController(ISmsDetailService smsDetailService)
        {
            _smsDetailService = smsDetailService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var smsDetails = await _smsDetailService.GetAllAsync();
            return Ok(smsDetails);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var smsDetail = await _smsDetailService.GetByIdAsync(id);
            if (smsDetail == null) 
                return NotFound("Sms kaydı bulunamadı.");
            return Ok(smsDetail);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] SmsDetailRequest request)
        {
            if (!ValidationHelper.IsValidPhoneNumber(request.PhoneNumber))
                return BadRequest("Telefon numarası geçersiz.");

            if (!ValidationHelper.IsValidDate(request.SendAt))
                return BadRequest("Tarih değeri geçersiz.");

            var created = await _smsDetailService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] SmsDetailRequest request)
        {
            var updated =  await _smsDetailService.UpdateAsync(id, request);
            if (updated == null)
                return NotFound("Güncellenecek sms kaydı bulunamadı.");

            return Ok(updated);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _smsDetailService.DeleteAsync(id);
            if (!success)
                return NotFound("Silinecek sms kaydı bulunamadı.");
            return NoContent();
        }
    }
}
