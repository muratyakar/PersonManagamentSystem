using DocumentGroupService.Models;
using DocumentGroupService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Identity.Client;

namespace DocumentGroupService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DocumentGroupController : ControllerBase
    {
        private readonly IDocumentGroupService _documentGroupService;

        public DocumentGroupController(IDocumentGroupService documentGroupService)
        {
            _documentGroupService = documentGroupService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAsync()
        {
            var result = await _documentGroupService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetByIdAsync(int id)
        {
            var result = await _documentGroupService.GetByIdAsync(id);
            if (result == null)
                return NotFound("Document group not found.");
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddAsync([FromBody] DocumentGroupRequest request)
        {
            await _documentGroupService.AddAsync(request);
            return Ok("Document group successfully created");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateAsync(int id, [FromBody] DocumentGroupRequest request)
        {
            await _documentGroupService.UpdateAsync(id, request);
            return Ok("Document group successfully updated.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteAsync(int id)
        {
            await _documentGroupService.DeleteAsync(id);
            return Ok("Document group successfully deleted.");
        }
    }
}
