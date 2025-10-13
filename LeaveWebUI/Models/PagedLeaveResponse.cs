namespace LeaveWebUI.Models
{
    public class PagedLeaveResponse
    {
        public List<LeaveResponse> Data { get; set; } = new();
        public int TotalCount { get; set; }
    }
}
