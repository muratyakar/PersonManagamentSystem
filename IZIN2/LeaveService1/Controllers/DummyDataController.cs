using Bogus;
using LeaveService.Data;
using LeaveService.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Driver;

namespace LeaveService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DummyDataController : ControllerBase
    {
        private readonly LeaveDbContext _context;

        public DummyDataController(LeaveDbContext context)
        {
            _context = context;
        }

        [HttpPost("generate-leaves")]
        public async Task<IActionResult> GenerateLeaves()
        {
            int leaveCount = 900000;
            int personelCount = 100000;

            var leaveFaker = new Faker<Leave>()
                .RuleFor(l => l.PersonelInd, f => f.Random.Int(1, personelCount))
                .RuleFor(l => l.IzinBasZamani, f => f.Date.Between(DateTime.Today.AddDays(5), DateTime.Today.AddDays(15)))
                .RuleFor(l => l.IzinBitZamani, (f, l) => l.IzinBasZamani.AddDays(f.Random.Int(3, 10)))
                .RuleFor(l => l.IzinTipi, f => (int)f.PickRandom<LeaveTypeEnum>())
                .RuleFor(l => l.DigerAciklama, f => f.Lorem.Sentence());

            var leaves = leaveFaker.Generate(leaveCount);

            // MongoDB bulk insert
            await _context.Leaves.InsertManyAsync(leaves);

            return Ok(new { Message = $"{leaveCount} izin kaydı eklendi!" });
        }
    }
}
