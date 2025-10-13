using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PersonService.Entities;
using PersonService.Services.Abstract;

namespace PersonService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PersonController : ControllerBase
    {
        private readonly IPersonService _personService;
        private readonly IHttpClientFactory _httpClientFactory;

        public PersonController(IPersonService personService, IHttpClientFactory httpClientFactory)
        {
            _personService = personService;
            _httpClientFactory = httpClientFactory;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var person = await _personService.GetAllAsync();
            return Ok(person);
        }

        [HttpGet("paged")]
        public async Task<IActionResult> GetPaged([FromQuery] int page = 1, [FromQuery] int pageSize = 100)
        {
            if (page < 1 || pageSize < 1)
                return BadRequest("Sayfa numarası ve sayfa boyutu 1'den küçük olamaz.");

            var person = await _personService.GetAllAsync();
            var totalCount = person.Count();
            var pagedPerson = person.Skip((page - 1) * pageSize).Take(pageSize).ToList();

            var response = new
            {
                Data = pagedPerson,
                TotalCount = totalCount,
                Page = page,
                PageSize = pageSize
            };

            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var person = await _personService.GetByIdAsync(id);
            if (person == null)
                return NotFound();

            return Ok(person);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Persons person)
        {
            var created = await _personService.CreateAsync(person);

            // SearchService'e Elasticsearch'e kaydetmek için çağrı
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var searchModel = new
                {
                    Id = person.Id.ToString(),
                    Ad = person.Ad,
                    Soyad = person.Soyad,
                    TCKNO = person.TCKNO,
                    SicilNo = person.SicilNo,
                    IseBasTar = person.IseBasTar,
                    IstenCikTar = person.IstenCikTar,
                    Eposta = person.Eposta,
                    SGKNo = person.SGKNo,
                    DogumTarihi = person.DogumTarihi,
                    DogumYeri = person.DogumYeri,
                    Cinsiyet = person.Cinsiyet,
                    EngelDerecesi = person.EngelDerecesi,
                    Uyrugu = person.Uyrugu,
                    AskerlikID = person.AskerlikID,
                    TescilTarihi = person.TescilTarihi,
                    KanGrubu = person.KanGrubu,
                    AnneAdi = person.AnneAdi,
                    BabaAdi = person.BabaAdi,
                    MedeniDurumu = person.MedeniDurumu,
                    EsCalismaDurumu = person.EsCalismaDurumu,
                    CocukSayisi = person.CocukSayisi,
                    Adres = person.Adres,
                    AdresDevami = person.AdresDevami,
                    Ilce = person.Ilce,
                    SehirId = person.SehirId,
                    Ulke = person.Ulke,
                    PostaKodu = person.PostaKodu,
                    TelefonCep = person.TelefonCep,
                    BTHBankAdi = person.BTHBankAdi,
                    BHNO = person.BHNO,
                    BHIIBAN = person.BHIIBAN,
                    ADAdiSoyadi = person.ADAdiSoyadi,
                    ADTelefon = person.ADTelefon,
                    ADYakinlik = person.ADYakinlik,
                    CalismaTipi = person.CalismaTipi,
                    SozlesmeTipi = person.SozlesmeTipi,
                    SozlesmeBasTar = person.SozlesmeBasTar,
                    SozlesmeBitTar = person.SozlesmeBitTar,
                    PTGunSayisi = person.PTGunSayisi,
                    PTGunSaati = person.PTGunSaati,
                    PTTatilSuresi = person.PTTatilSuresi,
                    PTSigortaGunSayisi = person.PTSigortaGunSayisi,
                    AsgariUcret = person.AsgariUcret,
                    Ucret = person.Ucret,
                    UcretPB = person.UcretPB,
                    UcretPeriyodu = person.UcretPeriyodu,
                    Durum = person.Durum,
                    Resim = person.Resim,
                    Yoneticidir = person.Yoneticidir,
                    FirmaInd = person.FirmaInd,
                    SubeInd = person.SubeInd,
                    BirimInd = person.BirimInd,
                    YoneticiInd = person.YoneticiInd,
                    GorevInd = person.GorevInd,
                    Locked = person.Locked,
                    Deleted = person.Deleted,
                    KaydedenID = person.KaydedenID,
                    KayitTarihi = person.KayitTarihi,
                    DegID = person.DegID,
                    DegTarihi = person.DegTarihi,
                    DataSource = "sql",
                    IndexedAt = DateTime.UtcNow
                };

                // API Gateway üzerinden SearchService'e çağrı
                await httpClient.PostAsJsonAsync("http://apigatewayservice:8080/search/api/search/index/person", searchModel);
            }
            catch (Exception ex)
            {
                // SearchService hatası ana işlemi etkilemesin, sadece log'la
                Console.WriteLine($"SearchService entegrasyon hatası: {ex.Message}");
            }

            return CreatedAtAction(nameof(GetById), new { id = person.Id }, person);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Persons person)
        {
            var updated = await _personService.UpdateAsync(person, id);
            if (updated == null)
                return NotFound();

            // SearchService'e güncelleme için çağrı
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                var searchModel = new
                {
                    Id = person.Id.ToString(),
                    Ad = person.Ad,
                    Soyad = person.Soyad,
                    TCKNO = person.TCKNO,
                    SicilNo = person.SicilNo,
                    IseBasTar = person.IseBasTar,
                    IstenCikTar = person.IstenCikTar,
                    Eposta = person.Eposta,
                    SGKNo = person.SGKNo,
                    DogumTarihi = person.DogumTarihi,
                    DogumYeri = person.DogumYeri,
                    Cinsiyet = person.Cinsiyet,
                    EngelDerecesi = person.EngelDerecesi,
                    Uyrugu = person.Uyrugu,
                    AskerlikID = person.AskerlikID,
                    TescilTarihi = person.TescilTarihi,
                    KanGrubu = person.KanGrubu,
                    AnneAdi = person.AnneAdi,
                    BabaAdi = person.BabaAdi,
                    MedeniDurumu = person.MedeniDurumu,
                    EsCalismaDurumu = person.EsCalismaDurumu,
                    CocukSayisi = person.CocukSayisi,
                    Adres = person.Adres,
                    AdresDevami = person.AdresDevami,
                    Ilce = person.Ilce,
                    SehirId = person.SehirId,
                    Ulke = person.Ulke,
                    PostaKodu = person.PostaKodu,
                    TelefonCep = person.TelefonCep,
                    BTHBankAdi = person.BTHBankAdi,
                    BHNO = person.BHNO,
                    BHIIBAN = person.BHIIBAN,
                    ADAdiSoyadi = person.ADAdiSoyadi,
                    ADTelefon = person.ADTelefon,
                    ADYakinlik = person.ADYakinlik,
                    CalismaTipi = person.CalismaTipi,
                    SozlesmeTipi = person.SozlesmeTipi,
                    SozlesmeBasTar = person.SozlesmeBasTar,
                    SozlesmeBitTar = person.SozlesmeBitTar,
                    PTGunSayisi = person.PTGunSayisi,
                    PTGunSaati = person.PTGunSaati,
                    PTTatilSuresi = person.PTTatilSuresi,
                    PTSigortaGunSayisi = person.PTSigortaGunSayisi,
                    AsgariUcret = person.AsgariUcret,
                    Ucret = person.Ucret,
                    UcretPB = person.UcretPB,
                    UcretPeriyodu = person.UcretPeriyodu,
                    Durum = person.Durum,
                    Resim = person.Resim,
                    Yoneticidir = person.Yoneticidir,
                    FirmaInd = person.FirmaInd,
                    SubeInd = person.SubeInd,
                    BirimInd = person.BirimInd,
                    YoneticiInd = person.YoneticiInd,
                    GorevInd = person.GorevInd,
                    Locked = person.Locked,
                    Deleted = person.Deleted,
                    KaydedenID = person.KaydedenID,
                    KayitTarihi = person.KayitTarihi,
                    DegID = person.DegID,
                    DegTarihi = person.DegTarihi,
                    DataSource = "sql",
                    IndexedAt = DateTime.UtcNow
                };

                // API Gateway üzerinden SearchService'e çağrı
                await httpClient.PutAsJsonAsync("http://apigatewayservice:8080/search/api/search/index/person", searchModel);
            }
            catch (Exception ex)
            {
                // SearchService hatası ana işlemi etkilemesin, sadece log'la
                Console.WriteLine($"SearchService entegrasyon hatası: {ex.Message}");
            }

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _personService.DeleteAsync(id);
            if (!success)
                return NotFound();

            // SearchService'e silme için çağrı
            try
            {
                var httpClient = _httpClientFactory.CreateClient();
                await httpClient.DeleteAsync($"http://apigatewayservice:8080/search/api/search/index/person/{id}");
            }
            catch (Exception ex)
            {
                // SearchService hatası ana işlemi etkilemesin, sadece log'la
                Console.WriteLine($"SearchService entegrasyon hatası: {ex.Message}");
            }

            return NoContent();
        }
    }
}

