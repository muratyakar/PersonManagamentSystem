using LogsService.Models;
using LogsService.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LogsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LoginLogController : ControllerBase
    {
        private readonly ILoginLogService _loginLogService;

        public LoginLogController(ILoginLogService loginLogService)
        {
            _loginLogService = loginLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var logs = await _loginLogService.GetAllAsync();
            return Ok(logs);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var log = await _loginLogService.GetByIdAsync(id);
            if (log == null)
                return BadRequest("Login log not found.");
            return Ok(log);
        }

        [HttpPost]
        public async Task<IActionResult> Add(LoginLogRequest request)
        {
            await _loginLogService.AddAsync(request);
            return Ok("Login log added successfully.");
        }
    }
}
