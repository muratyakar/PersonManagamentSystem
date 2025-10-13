using Microsoft.AspNetCore.Mvc;
using SearchService.Models;
using SearchService.Services;

namespace SearchService.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SearchController : ControllerBase
    {
        private readonly IElasticsearchService _elasticsearchService;

        public SearchController(IElasticsearchService elasticsearchService)
        {
            _elasticsearchService = elasticsearchService;
        }

        // Leave arama endpoint'leri
        [HttpPost("search")]
        public async Task<IActionResult> SearchLeaves([FromBody] LeaveSearchRequest request)
        {
            var result = await _elasticsearchService.SearchLeavesAsync(request);
            return Ok(result);
        }

        [HttpGet("search")]
        public async Task<IActionResult> SearchLeavesGet([FromQuery] LeaveSearchRequest request)
        {
            var result = await _elasticsearchService.SearchLeavesAsync(request);
            return Ok(result);
        }

        // Person arama endpoint'leri
        [HttpPost("search/person")]
        public async Task<IActionResult> SearchPersons([FromBody] PersonSearchRequest request)
        {
            var result = await _elasticsearchService.SearchPersonsAsync(request);
            return Ok(result);
        }

        [HttpGet("search/person")]
        public async Task<IActionResult> SearchPersonsGet([FromQuery] PersonSearchRequest request)
        {
            var result = await _elasticsearchService.SearchPersonsAsync(request);
            return Ok(result);
        }

        // İndeks yönetimi
        [HttpPost("index/create")]
        public async Task<IActionResult> CreateIndex()
        {
            var result = await _elasticsearchService.CreateIndexAsync();
            return Ok(new { success = result });
        }

        [HttpDelete("index")]
        public async Task<IActionResult> DeleteIndex()
        {
            var result = await _elasticsearchService.DeleteIndexAsync();
            return Ok(new { success = result });
        }

        // Leave CRUD endpoint'leri
        [HttpPost("index/leave")]
        public async Task<IActionResult> IndexLeave([FromBody] LeaveSearchModel leave)
        {
            var result = await _elasticsearchService.IndexLeaveAsync(leave);
            return Ok(new { success = result });
        }

        [HttpPut("index/leave")]
        public async Task<IActionResult> UpdateLeave([FromBody] LeaveSearchModel leave)
        {
            var result = await _elasticsearchService.UpdateLeaveAsync(leave);
            return Ok(new { success = result });
        }

        [HttpDelete("index/leave/{id}")]
        public async Task<IActionResult> DeleteLeave(string id)
        {
            var result = await _elasticsearchService.DeleteLeaveAsync(id);
            return Ok(new { success = result });
        }

        // Person CRUD endpoint'leri
        [HttpPost("index/person")]
        public async Task<IActionResult> IndexPerson([FromBody] PersonSearchModel person)
        {
            var result = await _elasticsearchService.IndexPersonAsync(person);
            return Ok(new { success = result });
        }

        [HttpPut("index/person")]
        public async Task<IActionResult> UpdatePerson([FromBody] PersonSearchModel person)
        {
            var result = await _elasticsearchService.UpdatePersonAsync(person);
            return Ok(new { success = result });
        }

        [HttpDelete("index/person/{id}")]
        public async Task<IActionResult> DeletePerson(string id)
        {
            var result = await _elasticsearchService.DeletePersonAsync(id);
            return Ok(new { success = result });
        }

        // İstatistikler
        [HttpGet("stats")]
        public async Task<IActionResult> GetStats()
        {
            var totalCount = await _elasticsearchService.GetTotalCountAsync();
            return Ok(new { totalCount });
        }

        // Health check
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
        }
    }
}
