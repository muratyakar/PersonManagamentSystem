namespace ExpenseReceiptService.Models.Requests
{
    public class ExpenseReceiptRequest
    {
        public string? ImagePath { get; set; }
        public Guid? ExpenseCode { get; set; }
        public int? ExpenseTypeId { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public float? ReceiptAmount { get; set; }
        public int? TaxRate { get; set; }
        public string? Description { get; set; }
        public bool IsLocked { get; set; } = false;
        public bool IsDeleted { get; set; } = false;
        public int? CreatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
