using LeaveService.Entities;
using System.ComponentModel.DataAnnotations;

namespace LeaveService.Models
{
    public class LeaveRequest
    {
        [Required]
        public int PersoneInd { get; set; }

        [Required]
        public LeaveTypeEnum IzinTipi { get; set; }

        [Required]
        public DateTime IzinBasZamani { get; set; }


        public string? IzinAdresi { get; set; }
        public string? DigerAciklama { get; set; }
        public GenderEnum Cinsiyet { get; set; }
        public DateTime DogumTarihi { get; set; }
    }
}
