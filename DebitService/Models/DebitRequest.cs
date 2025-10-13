namespace DebitService.Models
{
    public class DebitRequest
    {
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
        public string? ApprovalNote { get; set; }
        public DateTime? Date {  get; set; }
    }
}
