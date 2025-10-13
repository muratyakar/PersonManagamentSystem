using Azure.Core;
using DocumentControlTypeService.Models;
using DocumentControlTypeService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DocumentControlTypeService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentControlTypeController : ControllerBase
    {
        private readonly IDocumentControlTypeService _documentControlTypeService;

        public DocumentControlTypeController(IDocumentControlTypeService documentControlTypeService)
        {
            _documentControlTypeService = documentControlTypeService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _documentControlTypeService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _documentControlTypeService.GetByIdAsync(id);
            if (result == null) return NotFound();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DocumentControlTypeRequest request)
        {
            await _documentControlTypeService.AddAsync(request);
            return Ok("Document control type created successfully.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DocumentControlTypeRequest request)
        {
            await _documentControlTypeService.UpdateAsync(id, request);
            return Ok("Document control type updated successfully.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _documentControlTypeService.DeleteAsync(id);
            return Ok("Document control type updated successfully.");
        }
    }
}
