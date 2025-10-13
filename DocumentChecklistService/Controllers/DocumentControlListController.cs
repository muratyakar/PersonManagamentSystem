using DocumentControlListService.Models;
using DocumentControlListService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentControlListService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentControlListController : ControllerBase
    {
        private readonly IDocumentControlListService _documentControlListService;

        public DocumentControlListController(IDocumentControlListService documentControlListService)
        {
            _documentControlListService = documentControlListService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _documentControlListService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _documentControlListService.GetByIdAsync(id);
            if (result == null)
                return NotFound("Document not found.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] DocumentControlListRequest request)
        {
            await _documentControlListService.AddAsync(request);
            return Ok("Document created successfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DocumentControlListRequest request)
        {
            var existing = await _documentControlListService.GetByIdAsync(id);
            if (existing == null)
                return NotFound("Document not found.");

            await _documentControlListService.UpdateAsync(id, request);
            return Ok("Document updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            var existing = await _documentControlListService.GetByIdAsync(id);
            if (existing == null)
                return NotFound("Document not found.");

            await _documentControlListService.DeleteAsync(id);
            return Ok("Document deleted successfully.");
        }
    }
}
