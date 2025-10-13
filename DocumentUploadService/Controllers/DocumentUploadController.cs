using DocumentUploadService.Models;
using DocumentUploadService.Services.Interfaces;
using DocumentUploadService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentUploadService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentUploadController : ControllerBase
    {
        private readonly IDocumentUploadService _documentUploadService;

        public DocumentUploadController(IDocumentUploadService documentUploadService)
        {
            _documentUploadService = documentUploadService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _documentUploadService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _documentUploadService.GetByIdAsync(id);
            if (result == null) return NotFound("Document upload not found");
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DocumentUploadRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid date.");

            await _documentUploadService.AddAsync(request);
            return Ok("Document upload created successfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DocumentUploadRequest request)
        {
            if (!DateHelper.IsValidDate(request.CreatedAt))
                return BadRequest("Invalid date.");

            await _documentUploadService.UpdateAsync(id, request);
            return Ok("Document upload updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _documentUploadService.DeleteAsync(id);
            return Ok("Document upload deleted successfully.");
        }
    }
}
