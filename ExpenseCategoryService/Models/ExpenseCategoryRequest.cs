namespace ExpenseCategoryService.Models
{
    public class ExpenseCategoryRequest
    {
        public int? Order { get; set; }
        public int? CompanyId { get; set; }
        public string? CategoryName { get; set; }
        public string? Description { get; set; }
        public bool IsLocked { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
