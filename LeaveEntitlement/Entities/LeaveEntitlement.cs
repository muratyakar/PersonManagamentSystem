namespace LeaveEntitlementService.Entities
{
    public class LeaveEntitlement
    {
        public Guid Ind { get; set; }
        public Guid? TopluInd { get; set; }
        public Guid? FirmaInd { get; set; }
        public Guid? SubeInd { get; set; }
        public Guid? BirimInd { get; set; }
        public int? PersonelId { get; set; }

        public int HakedeSuresiGun { get; set; }
        public int HakedeSuresiSaat { get; set; }
        public int HakedeSuresiDk { get; set; }

        public DateTime? SonrakiHakEdisZamani { get; set; }
        public int? IzinTipi { get; set; }
        public string? Aciklama { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }

        public string? KayK { get; set; }
        public DateTime? KayT { get; set; }
        public string? DegK { get; set; }
        public DateTime? DegT { get; set; }

        public int? OnaySureciInd { get; set; }
        public int? OnayAsamasi { get; set; }
        public string? OnayMetni { get; set; }
        public bool Onaylandi { get; set; }
        public bool Reddedildi { get; set; }
    }
}
