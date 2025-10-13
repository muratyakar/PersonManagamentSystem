namespace KonturService.Models
{
    public class KonturResponse
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public DateTime? TransactionDate { get; set; }
        public int? InComing { get; set; }
        public int? Outgoing { get; set; }
        public string? Description { get; set; }
        public string? LongDescription { get; set; }
        public float? Price { get; set; }
        public float? TotalAmount { get; set; }
        public int? KonturType { get; set; }
        public DateTime? ExpiryDate { get; set; }

        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }

        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
