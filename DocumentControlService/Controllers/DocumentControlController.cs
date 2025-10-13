using DocumentControlService.Dtos;
using DocumentControlService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentControlService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentControlController : ControllerBase
    {
        private readonly IDocumentControlService _documentService;

        public DocumentControlController(IDocumentControlService documentService)
        {
            _documentService = documentService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _documentService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _documentService.GetByIdAsync(id);
            if (result == null)
                return NotFound("Document not found");
            return Ok(result);
        }

        [HttpGet("personel/{personelId}")]
        public async Task<IActionResult> GetByPersonelId(int personelId)
        {
            var result = await _documentService.GetByPersonelIdAsync(personelId);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DocumentControlCreateRequest request)
        {
            var created = await _documentService.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DocumentControlUpdateRequest request)
        {
            var updated = await _documentService.UpdateAsync(request);
            if (!updated)
                return NotFound("Document not found or already deleted");
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _documentService.DeleteAsync(id);
            if (!deleted)
                return NotFound("Document not found or already deleted");
            return NoContent();
        }
    }
}
