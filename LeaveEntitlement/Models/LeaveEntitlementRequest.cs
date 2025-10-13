namespace LeaveEntitlementService.Models
{
    public class LeaveEntitlementRequest
    {
        public int PersonelId { get; set; }
        public int HakedeSuresiGun { get; set; }
        public int HakedeSuresiSaat { get; set; }
        public int HakedeSuresiDk { get; set; }
        public DateTime? SonrakiHakEdisZamani { get; set; }
        public int? IzinTipi { get; set; }
        public string? Aciklama { get; set; }
    }
}
