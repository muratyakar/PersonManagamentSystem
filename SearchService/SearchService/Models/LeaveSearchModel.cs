using System.ComponentModel.DataAnnotations;

namespace SearchService.Models
{
    public class LeaveSearchModel
    {
        public string Id { get; set; } = string.Empty;
        public int? TopluInd { get; set; }
        public int? FirmaInd { get; set; }
        public int? SubeInd { get; set; }
        public int? BirimInd { get; set; }
        public int? PersonelInd { get; set; }
        public int? IzinSuresi { get; set; }
        public int? IzinSuresiSaat { get; set; }
        public int? IzinSuresiDk { get; set; }
        public DateTime IzinBasZamani { get; set; }
        public DateTime? IzinBitZamani { get; set; }
        public DateTime? IsbasiZamani { get; set; }
        public string? IzinAdresi { get; set; }
        public int IzinTipi { get; set; }
        public string? DigerAciklama { get; set; }
        public bool? KullanimDurumu { get; set; }
        public bool? TelafiYapildimi { get; set; }
        public int? TelafiSuresi { get; set; }
        public int? TelafiSuresiSaat { get; set; }
        public int? TelafiSuresiDk { get; set; }
        public int? VekaletInd { get; set; }
        public bool? Locked { get; set; }
        public bool? Deleted { get; set; }
        public int? KayK { get; set; }
        public DateTime? KayT { get; set; }
        public int? DegK { get; set; }
        public DateTime? DegT { get; set; }
        public int? OnaySureciInd { get; set; }
        public int? OnayAsamasi { get; set; }
        public string? OnayMetni { get; set; }
        public bool? Onaylandi { get; set; }
        public bool? Reddedildi { get; set; }
        
        // Elasticsearch için ek alanlar
        public string DataSource { get; set; } = string.Empty; // "sql" veya "mongo"
        public DateTime IndexedAt { get; set; } = DateTime.UtcNow;
    }
}
