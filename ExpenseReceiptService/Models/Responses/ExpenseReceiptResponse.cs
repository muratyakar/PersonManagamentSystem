namespace ExpenseReceiptService.Models.Responses
{
    public class ExpenseReceiptResponse
    {
        public int Id { get; set; }
        public string? ImagePath { get; set; }
        public Guid? ExpenseCode { get; set; }
        public int? ExpenseTypeId { get; set; }
        public int? CategoryId { get; set; }
        public DateTime? ReceiptDate { get; set; }
        public float? ReceiptAmount { get; set; }
        public int? TaxRate { get; set; }
        public string? Description { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
