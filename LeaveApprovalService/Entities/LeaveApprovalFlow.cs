namespace LeaveApprovalService.Entities
{
    public class LeaveApprovalFlow
    {
        public int Ind { get; set; }

        public string? OnayTuru { get; set; }
        public string? OSAdi { get; set; }
        public string? OSAciklama { get; set; }
        public int? FirmaInd { get; set; }
        public int? SubeInd { get; set; }

        public int? Y1Ind { get; set; }
        public int? Y2Ind { get; set; }
        public int? Y3Ind { get; set; }
        public int? Y4Ind { get; set; }
        public int? Y5Ind { get; set; }
        public int? Y6Ind { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }

        public string? KayK { get; set; }
        public DateTime? KayT { get; set; }

        public string? DegK { get; set; }
        public DateTime? DegT { get; set; }
    }
}
