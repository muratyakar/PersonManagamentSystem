namespace AllowanceService.Models
{
    public class AllowanceResponse
    {
        public int Id { get; set; }
        public int? PersonelId { get; set; }
        public DateTime? Date { get; set; }
        public string? Type { get; set; }
        public bool? IsPaid { get; set; }
        public string? TravelLocation { get; set; }
        public string? Description { get; set; }
    }
}
