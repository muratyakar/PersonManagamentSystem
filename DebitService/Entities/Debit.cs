using System.Reflection.Metadata.Ecma335;

namespace DebitService.Entities
{
    public class Debit
    {
        public int Id { get; set; }
        public Guid Code { get; set; }
        public int PersonelId { get; set; }
        public int? FirmId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public string? Description { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public int? ReturnedByPersonelId { get; set; }
        public float? Amount { get; set; }
        public int? DebitType { get; set; }
        public int? ItemCount { get; set; }
        public int? InventoryId { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int? ApprovalProcessId { get; set; }
        public int? ApprovalStage { get; set; }
        public string? ApprovalNote { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsRejected { get; set; }
    }
}
