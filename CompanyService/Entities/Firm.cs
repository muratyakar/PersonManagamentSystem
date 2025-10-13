namespace CompanyService.Entities
{
    public class Firm
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string? Address { get; set; }
        public int? CityId { get; set; }
        public string? District { get; set; }
        public string? CompanyName { get; set; }
        public string? CompanyAddress { get; set; }
        public string? EmployerType { get; set; }
        public string? SgkRegisterationNo { get; set; }
        public string? MersisNo { get; set; }
        public string? TaxOffice { get; set; }
        public string? TaxNo { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Web { get; set; }
        public string? LogoPath { get; set; }
        public bool Accepted { get; set; }
        public DateTime? AcceptedAt { get; set; }
        public DateTime? OpeningDate { get; set; }
        public float? Price { get; set; }
        public int? MaxPersonel { get; set; }
        public int? MaxDocument { get; set; }
        public int? MaxPrint { get; set; }
        public DateTime? ClosingDate { get; set; }
        public int? AuthorizedUserId { get; set; }
        public string? RepresentativeRole { get; set; }
        public int? RepresentativeUserId { get; set; }
        public int? ResponsibleUserId { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int Kontur { get; set; }
    }
}
