using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UserService.Models;
using UserService.Services.Interfaces;

namespace UserService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userservice;

        public UserController(IUserService userservice)
        {
            _userservice = userservice;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await _userservice.GetAllAsync();
            return Ok(users);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _userservice.GetByIdAsync(id);
            if (user == null)
                return NotFound("Kullanıcı bulunamadı.");
            return Ok(user);
        }

        [HttpPost]
        public async Task<IActionResult> Create(UserRequest request)
        {
            await _userservice.AddAsync(request);
            return Ok("Kullanıcı başarıyla oluşturuldu.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, UserRequest request)
        {
            await _userservice.UpdateAsync(id, request);
            return Ok("Kullanıcı başarıyla güncellendi.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userservice.DeleteAsync(id);
            return Ok("Kullanıcı başarıyla silindi.");
        }
    }
}
