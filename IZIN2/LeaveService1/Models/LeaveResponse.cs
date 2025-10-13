namespace LeaveService.Models
{
    public class LeaveResponse
    {
        public string Id { get; set; }
        public string LeaveType { get; set; }
        public int AllowedDays { get; set; }
        public string? Description { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
    }
}
