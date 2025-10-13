using DocumentDataService.Models;
using DocumentDataService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentDataService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentDataController : ControllerBase
    {
        private readonly IDocumentDataService _documentDataService;

        public DocumentDataController(IDocumentDataService documentDataService)
        {
            _documentDataService = documentDataService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _documentDataService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _documentDataService.GetByIdAsync(id);
            if (result == null) return NotFound($"Document data with ID {id} was not found.");
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DocumentDataRequest request)
        {
            await _documentDataService.AddAsync(request);
            return Ok("Document data created successfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DocumentDataRequest request)
        {
            var existing = await _documentDataService.GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Document data with ID {id} was not found.");

            await _documentDataService.UpdateAsync(id, request);
            return Ok("Document data updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _documentDataService.GetByIdAsync(id);
            if (existing == null)
                return NotFound($"Document data with ID {id} was not found.");

            await _documentDataService.DeleteAsync(id);
            return Ok("Document data deleted successfully.");
        }
    }
}
