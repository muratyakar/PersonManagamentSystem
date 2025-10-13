using DepartmentUnitService.Models;
using DepartmentUnitService.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DepartmentUnitService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentUnitController : ControllerBase
    {
        private readonly IDepartmentUnitService _departmentUnitService;

        public DepartmentUnitController(IDepartmentUnitService departmentUnitService)
        {
            _departmentUnitService = departmentUnitService;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _departmentUnitService.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var result = await _departmentUnitService.GetByIdAsync(id);
            if (result == null)
                return NotFound("Department unit not found.");

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] DepartmentUnitRequest request)
        {
            await _departmentUnitService.AddAsync(request);
            return Ok("Department unit successfully created.");
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] DepartmentUnitRequest request)
        {
            await _departmentUnitService.UpdateAsync(id, request);
            return Ok("Department unit successfully updated.");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _departmentUnitService.DeleteAsync(id);
            return Ok("Department unit successfully deleted.");
        }
    }
}
