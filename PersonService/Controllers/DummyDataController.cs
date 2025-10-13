using Bogus;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonService.Data;
using PersonService.Entities;
using EFCore.BulkExtensions;

namespace PersonService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DummyDataController : ControllerBase
    {
        private readonly PersonDbContext _context;

        public DummyDataController(PersonDbContext context)
        {
            _context = context;
        }


        [HttpPost("generate-personel")]
        public async Task<IActionResult> GeneratePersonel()
        {
            int personelCount = 100000;

            var personelFaker = new Faker<Persons>()
                .RuleFor(p => p.Ad, f => f.Name.FirstName())
                .RuleFor(p => p.Soyad, f => f.Name.LastName())
                .RuleFor(p => p.TCKNO, f => f.Random.ReplaceNumbers("###########"))
                .RuleFor(p => p.Eposta, f => f.Internet.Email())
                .RuleFor(p => p.DogumTarihi, f => f.Date.Between(new DateTime(1970, 1, 1), new DateTime(2000, 12, 31)))
                .RuleFor(p => p.Cinsiyet, f => f.PickRandom(new[] { "Kadın", "Erkek" }))
                .RuleFor(p => p.Adres, f => f.Address.FullAddress())
                .RuleFor(p => p.TelefonCep, f => f.Phone.PhoneNumber("05#########"));

            var personels = personelFaker.Generate(personelCount);

            await _context.BulkInsertAsync(personels);

            return Ok(new { Message = $"{personelCount} personel eklendi!" });
        }
    }
}
