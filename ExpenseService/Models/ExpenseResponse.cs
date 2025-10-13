namespace ExpenseService.Models
{
    public class ExpenseResponse
    {
        public int Id { get; set; }
        public Guid Code { get; set; }
        public int CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }
        public int PersonelId { get; set; }
        public string? Description { get; set; }
        public int Quantity { get; set; }
        public decimal ExpenseAmount { get; set; }
        public bool? IsPaid { get; set; }
    }
}
