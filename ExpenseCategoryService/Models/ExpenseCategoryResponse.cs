namespace ExpenseCategoryService.Models
{
    public class ExpenseCategoryResponse
    {
        public int Id { get; set; }
        public int? Order { get; set; }
        public int? CompanyId { get; set; }
        public string? CategoryName { get; set; }
        public string? Description { get; set; }
        public bool IsLocked { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
