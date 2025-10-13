namespace LeaveEntitlementService.Models
{
    public class LeaveEntitlementResponse
    {
        public Guid Ind { get; set; }
        public int? PersonelId { get; set; }
        public int? HakedeSuresiGun { get; set; }
        public int? HakedeSuresiSaat { get; set; }
        public int? HakedeSuresiDk { get; set; }
        public DateTime? SonrakiHakEdisZamani { get; set; }
        public int? IzinTipi { get; set; }
        public string? Aciklama { get; set; }
        public bool? Onaylandi { get; set; }
        public bool? Reddedildi { get; set; }
    }
}
