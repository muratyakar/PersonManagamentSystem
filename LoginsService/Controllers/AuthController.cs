using LoginsService.Core.DTO;
using LoginsService.Core.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace LoginsService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly ILoginService _loginService;
        private readonly ITokenService _tokenService;

        public AuthController(ILoginService loginService, ITokenService tokenService)
        {
            _loginService = loginService;
            _tokenService = tokenService;
        }


        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRecordDto loginDto)
        {
            var users = await _loginService.GetLoginsAsync(1000);
            var match = users.FirstOrDefault(u => u.Username == loginDto.Username && u.Code == loginDto.Code);

            if (match == null)
                return Unauthorized("Invalid username or code.");

            var token = _tokenService.GenerateToken(match.Username, match.Role);

            return Ok(new { Token = token });
        }
    }
}
