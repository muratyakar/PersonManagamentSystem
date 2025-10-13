using System.ComponentModel.DataAnnotations;

namespace EducationService.Entities
{
    public class Education
    {
        [Key]
        public int Ind { get; set; }

        public int? FirmaInd { get; set; }
        public int? SubeInd { get; set; }
        public int? BirimInd { get; set; }
        public int? PersonelInd { get; set; }

        public int? Durumu { get; set; }
        public int? Seviyesi { get; set; }

        [MaxLength(250)]
        public string? KurumAdi { get; set; }

        public DateTime? KayitTarihi { get; set; }
        public DateTime? MezuniyetTarihi { get; set; }

        [MaxLength(500)]
        public string? Aciklama { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }


        [MaxLength(50)]
        public string? KayK { get; set; }

        public DateTime? KayT { get; set; }

        [MaxLength(50)]
        public string DegK { get; set; }
        public DateTime? DegT { get; set; }
    }
}
