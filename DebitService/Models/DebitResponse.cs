namespace DebitService.Models
{
    public class DebitResponse
    {
        public int Id { get; set; }
        public Guid Code { get; set; }
        public int PersonelId { get; set; }
        public string? Description { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public DateTime? ReturnDate { get; set; }
        public float? Amount { get; set; }
        public int? DebitType { get; set; }
        public int? ItemCount { get; set; }
        public bool? IsApproved { get; set; }
        public bool? IsRejected { get; set; }
        public string? ApprovalNote { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
