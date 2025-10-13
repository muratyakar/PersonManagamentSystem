namespace LeaveDecisionService.Entities
{
    public class LeaveDecision
    {
        public int Ind { get; set; }

        public int? PozisyonTipi { get; set; }
        public int? FirmaInd { get; set; }
        public int? SubeInd { get; set; }
        public int? BirimInd { get; set; }
        public int? PersonelInd { get; set; }
        public int? YoneticiInd { get; set; }
        public int? GorevId { get; set; }

        public DateTime? CalismaTarihi { get; set; }
        public DateTime? PozisyonBasTarihi { get; set; }
        public DateTime? PozisyonBitTarihi { get; set; }

        public int? PozisyonSuresiSaat { get; set; }
        public int? PozisyonSuresiDakika { get; set; }
        public int? PozisyonSuresi { get; set; }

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

        public int? Siralama { get; set; }
    }
}
