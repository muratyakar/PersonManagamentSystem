using LoginsService.Core.DTO;
using LoginsService.Core.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoginsService.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class LoginsController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginsController(ILoginService loginService)
        {
            _loginService = loginService;
        }


        [HttpGet]
        public async Task<ActionResult<IEnumerable<LoginRecordDto>>> GetAll([FromQuery] int top = 1000)
        {
            var logins = await _loginService.GetLoginsAsync(top);
            return Ok(logins);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LoginRecordDto>> GetById(int id)
        {
            var login = await _loginService.GetLoginByIdAsync(id);
            if (login == null) return NotFound();
            return Ok(login);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] LoginRecordDto loginRecordDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _loginService.CreateLoginAsync(loginRecordDto);
            return CreatedAtAction(nameof(GetById), new { id = loginRecordDto.Id }, loginRecordDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] LoginRecordDto loginRecordDto)
        {
            if (id != loginRecordDto.Id)
                return BadRequest("ID mismatch.");

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var existing = await _loginService.GetLoginByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _loginService.UpdateLoginAsync(loginRecordDto);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existing = await _loginService.GetLoginByIdAsync(id);
            if (existing == null)
                return NotFound();

            await _loginService.DeleteLoginAsync(id);
            return NoContent();
        }
    }
}
