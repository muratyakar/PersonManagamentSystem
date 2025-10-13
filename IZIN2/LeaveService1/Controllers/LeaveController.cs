using AutoMapper;
using LeaveService.Business;
using LeaveService.Data;
using LeaveService.Entities;
using LeaveService.Filters;
using LeaveService.Models;
using LeaveService.Services;
using LeaveService.Services.Abstract;
using LeaveService.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;

namespace LeaveService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [ServiceFilter(typeof(JsonKeyValueFilter))]
    public class LeaveController : ControllerBase
    {
        private readonly LeaveDbContext _context;
        private readonly LeaveTypeBase _leaveTypeService;
        private readonly ILeaveBusiness _leaveBusiness;
        private readonly IMapper _mapper;
        private readonly IRedisCacheService _cache;

        public LeaveController(LeaveDbContext context, LeaveTypeBase leaveTypeService, ILeaveBusiness leaveBusiness, IMapper mapper, IRedisCacheService cache)
        {
            _context = context;
            _leaveTypeService = leaveTypeService;
            _leaveBusiness = leaveBusiness;
            _mapper = mapper;
            _cache = cache;
        }


        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var ip = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault()
                     ?? HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
            string rateLimitKey = $"rate:leave:get:{ip}";
            var countStr = await _cache.GetAsync(rateLimitKey);
            int count = 0;
            if (!string.IsNullOrEmpty(countStr))
                int.TryParse(countStr, out count);
            if (count >= 5)
                return StatusCode(429, "Çok fazla istek gönderdiniz. Lütfen 1 dakika sonra tekrar deneyin.");
            await _cache.SetAsync(rateLimitKey, (count + 1).ToString(), TimeSpan.FromMinutes(1));


            string cacheKey = "leaves:all";

            var cachedLeavesJson = await _cache.GetAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedLeavesJson))
            {
                var cachedLeaves = JsonSerializer.Deserialize<List<LeaveResponse>>(cachedLeavesJson);
                if (cachedLeaves != null)
                {
                    return Ok(cachedLeaves);
                }
            }

            var leaves = await _leaveBusiness.GetAllAsync();

            var json = JsonSerializer.Serialize(leaves);
            await _cache.SetAsync(cacheKey, json, TimeSpan.FromMinutes(10));

            return Ok(leaves);
        }


        [HttpGet("{id}")]
        public async Task<IActionResult> GetLeaveById(string id)
        {
            var leaveResponse = await _leaveBusiness.GetLeaveByIdAsync(id);
            if (leaveResponse == null)
                return NotFound();

            return Ok(leaveResponse);
        }

        [HttpGet("personel/{personelId}")]
        public async Task<IActionResult> GetLeavesByPersonelId(int personelId)
        {
            var leaves = await _leaveBusiness.GetLeavesByPersonelIdAsync(personelId);
            if (leaves == null || !leaves.Any())
                return NotFound("Bu personel için izin kaydı bulunamadı.");

            return Ok(leaves);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPagedLeaves([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            if (page < 1 || pageSize < 1)
                return BadRequest("Sayfa numarası ve sayfa boyutu 1'den küçük olamaz.");

            Console.WriteLine($"API: Page={page}, PageSize={pageSize}");

            string cacheKey = $"leaves:paged:page:{page}:size:{pageSize}";

            var cachedResult = await _cache.GetAsync(cacheKey);
            if (!string.IsNullOrEmpty(cachedResult))
            {
                Console.WriteLine($"API: Cache hit for key: {cacheKey}");
                var cachedResponse = JsonSerializer.Deserialize<object>(cachedResult);
                return Ok(cachedResponse);
            }

            Console.WriteLine($"API: Cache miss for key: {cacheKey}");

            var leaves = await _leaveBusiness.GetPagedLeavesAsync(page, pageSize);
            var totalCount = await _leaveBusiness.GetTotalCountAsync();

            Console.WriteLine($"API: Retrieved {leaves.Count} leaves, TotalCount={totalCount}");

            var response = new
            {
                Data = leaves,
                TotalCount = totalCount
            };

            var json = JsonSerializer.Serialize(response);
            await _cache.SetAsync(cacheKey, json, TimeSpan.FromMinutes(10));

            return Ok(response);
        }



        [ServiceFilter(typeof(JsonKeyValueFilter))]
        [HttpPost]
        public async Task<IActionResult> CreateLeave([FromBody] LeaveRequest request)
        {
            var userId = request.PersoneInd;
            string rateLimitKey = $"rate:leave:post:user:{userId}:{DateTime.UtcNow:yyyyMMdd}";
            var countStr = await _cache.GetAsync(rateLimitKey);
            int count = 0;
            if (!string.IsNullOrEmpty(countStr))
                int.TryParse(countStr, out count);
            if (count >= 3)
                return StatusCode(429, "Günlük izin talep hakkınızı aştınız. Lütfen yarın tekrar deneyin.");
            await _cache.SetAsync(rateLimitKey, (count + 1).ToString(), TimeSpan.FromDays(1));

            var details = _leaveTypeService.GetLeaveTypeDetails();
            var validation = LeaveValidator.Validate(request, details);

            if (validation == null)
                return BadRequest("İzin türü bu kullanıcı için geçerli değil.");

            var detail = details.FirstOrDefault(d => d.LeaveType == request.IzinTipi);
            int izinSuresi = detail?.DefaultDays ?? 0;

            var izin = new Leave
            {
                PersonelInd = request.PersoneInd,
                IzinTipi = (int)request.IzinTipi,
                IzinBasZamani = request.IzinBasZamani,
                IzinBitZamani = request.IzinBasZamani.AddDays(izinSuresi),
                IzinAdresi = request.IzinAdresi,
                DigerAciklama = request.DigerAciklama,
                KullanimDurumu = true,
                KayT = DateTime.Now
            };

            // MongoDB insert
            await _context.Leaves.InsertOneAsync(izin);

            // SearchService'e Elasticsearch'e kaydetmek için çağrı
            try
            {
                using var httpClient = new HttpClient();
                var searchModel = new
                {
                    Id = izin.Id,
                    PersonelInd = izin.PersonelInd,
                    IzinBasZamani = izin.IzinBasZamani,
                    IzinBitZamani = izin.IzinBitZamani,
                    IzinTipi = izin.IzinTipi,
                    IzinAdresi = izin.IzinAdresi,
                    DigerAciklama = izin.DigerAciklama,
                    DataSource = "mongo",
                    IndexedAt = DateTime.UtcNow
                };

                // API Gateway üzerinden SearchService'e çağrı
                await httpClient.PostAsJsonAsync("http://localhost:5078/search/api/search/index/leave", searchModel);
            }
            catch (Exception ex)
            {
                // SearchService hatası ana işlemi etkilemesin, sadece log'la
                Console.WriteLine($"SearchService entegrasyon hatası: {ex.Message}");
            }

            await _cache.RemoveAsync("leaves:all");
            await _cache.RemovePatternAsync("leaves:paged:*");

            return Ok(validation);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteLeave(string id)
        {
            var success = await _leaveBusiness.DeleteLeaveAsync(id);
            if (!success)
                return NotFound("İzin kaydı bulunamadı.");


            await _cache.RemoveAsync("leaves:all");
            await _cache.RemovePatternAsync("leaves:paged:*");

            return Ok("İzin kaydı başarıyla silindi.");
        }

        [HttpDelete("personel/{personelId}")]
        public async Task<IActionResult> DeleteLeavesByPersonelId(int personelId)
        {
            var deletedCount = await _leaveBusiness.DeleteLeavesByPersonelIdAsync(personelId);

            if (deletedCount == 0)
                return NotFound("Bu personel için izin kaydı bulunamadı.");


            await _cache.RemoveAsync("leaves:all");
            await _cache.RemovePatternAsync("leaves:paged:*");

            return Ok($"Personele ait {deletedCount} izin kaydı başarıyla silindi.");
        }
    }
}
