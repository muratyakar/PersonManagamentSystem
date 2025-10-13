using ForeignLanguageService.Models;
using ForeignLanguageService.Services.Abstract;
using ForeignLanguageService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ForeignLanguageService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ForeignLanguageController : ControllerBase
    {
        private readonly IForeignLanguageService _service;

        public ForeignLanguageController(IForeignLanguageService service)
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
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _service.GetByIdAsync(id);
            if (result == null)
                return NotFound();

            return Ok(result);
        }


        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ForeignLanguageRequest request)
        {
            request.LanguageCode = StringHelper.TrimOrNull(request.LanguageCode);
            request.LanguageName = StringHelper.TrimOrNull(request.LanguageName);
            request.Description = StringHelper.TrimOrNull(request.Description);

            await _service.AddAsync(request);
            return Ok("Foreign language record successfully created.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ForeignLanguageRequest request)
        {
            request.LanguageCode = StringHelper.TrimOrNull(request.LanguageCode);
            request.LanguageName = StringHelper.TrimOrNull(request.LanguageName);
            request.Description = StringHelper.TrimOrNull(request.Description);

            await _service.UpdateAsync(id, request);
            return Ok("Foreign language record successfully updated.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return Ok("Foreign language record successfully deleted.");
        }
    }
}
