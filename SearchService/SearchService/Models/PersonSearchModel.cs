using System.ComponentModel.DataAnnotations;

namespace SearchService.Models
{
    public class PersonSearchModel
    {
        public string Id { get; set; } = string.Empty;
        public string Ad { get; set; } = string.Empty;
        public string Soyad { get; set; } = string.Empty;
        public string TCKNO { get; set; } = string.Empty;
        public string? SicilNo { get; set; }
        public DateTime? IseBasTar { get; set; }
        public DateTime? IstenCikTar { get; set; }
        public string Eposta { get; set; } = string.Empty;
        public string? SGKNo { get; set; }
        public DateTime? DogumTarihi { get; set; }
        public string? DogumYeri { get; set; }
        public string Cinsiyet { get; set; } = string.Empty;
        public string? EngelDerecesi { get; set; }
        public string? Uyrugu { get; set; }
        public string? AskerlikID { get; set; }
        public string? TescilTarihi { get; set; }
        public string? KanGrubu { get; set; }
        public string? AnneAdi { get; set; }
        public string? BabaAdi { get; set; }
        public string? MedeniDurumu { get; set; }
        public bool? EsCalismaDurumu { get; set; }
        public int? CocukSayisi { get; set; }
        public string Adres { get; set; } = string.Empty;
        public string? AdresDevami { get; set; }
        public string? Ilce { get; set; }
        public int? SehirId { get; set; }
        public string? Ulke { get; set; }
        public string? PostaKodu { get; set; }
        public string TelefonCep { get; set; } = string.Empty;
        public string? BTHBankAdi { get; set; }
        public string? BHNO { get; set; }
        public string? BHIIBAN { get; set; }
        public string? ADAdiSoyadi { get; set; }
        public string? ADTelefon { get; set; }
        public string? ADYakinlik { get; set; }
        public string? CalismaTipi { get; set; }
        public string? SozlesmeTipi { get; set; }
        public DateTime? SozlesmeBasTar { get; set; }
        public DateTime? SozlesmeBitTar { get; set; }
        public string? PTGunSayisi { get; set; }
        public string? PTGunSaati { get; set; }
        public string? PTTatilSuresi { get; set; }
        public string? PTSigortaGunSayisi { get; set; }
        public decimal? AsgariUcret { get; set; }
        public decimal? Ucret { get; set; }
        public string? UcretPB { get; set; }
        public string? UcretPeriyodu { get; set; }
        public string? Durum { get; set; }
        public string? Resim { get; set; }
        public bool? Yoneticidir { get; set; }
        public int? FirmaInd { get; set; }
        public int? SubeInd { get; set; }
        public int? BirimInd { get; set; }
        public int? YoneticiInd { get; set; }
        public int? GorevInd { get; set; }
        public bool? Locked { get; set; }
        public bool? Deleted { get; set; }
        public int? KaydedenID { get; set; }
        public DateTime? KayitTarihi { get; set; }
        public int? DegID { get; set; }
        public DateTime? DegTarihi { get; set; }
        
        // Elasticsearch için ek alanlar
        public string DataSource { get; set; } = string.Empty; // "sql" veya "mongo"
        public DateTime IndexedAt { get; set; } = DateTime.UtcNow;
    }
}
