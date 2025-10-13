using DocumentApprovalService.Models;
using DocumentApprovalService.Services;
using DocumentApprovalService.Services.Interfaces;
using DocumentApprovalService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentApprovalService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentApprovalController : ControllerBase
    {
        private readonly IDocumentApprovalService _service;

        public DocumentApprovalController(IDocumentApprovalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound("Belge Onayı bulunamadı.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DocumentApprovalRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!ValidationHelper.IsNotEmpty(request.ApprovalName))
                return BadRequest("Title is required.");

            if (!ValidationHelper.IsValidDate(request.DocumentSignedDate))
                return BadRequest("RequestDate is not valid.");

            await _service.AddAsync(request);
            return StatusCode(201); 
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DocumentApprovalRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (!ValidationHelper.IsNotEmpty(request.ApprovalName))
                return BadRequest("Belge ismi gerekli.");

            if (!ValidationHelper.IsValidDate(request.DocumentSignedDate))
                return BadRequest("Belge onayı geçerli değil.");

            var existing = await _service.GetByIdAsync(id);
            if (existing == null)
                return NotFound("Belge ID geçerli değil.");

            await _service.UpdateAsync(id, request);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _service.GetByIdAsync(id);
            if (existing == null)
                return NotFound("Belge ID geçerli değil.");

            await _service.DeleteAsync(id);
            return NoContent();
        }

    }
}
