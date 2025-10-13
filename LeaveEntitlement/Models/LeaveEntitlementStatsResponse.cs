namespace LeaveEntitlementService.Models
{
    public class LeaveEntitlementStatsResponse
    {
        public int TotalEntitlements { get; set; }
        public int ApprovedCount { get; set; }
        public int RejectedCount { get; set; }
        public int PendingCount { get; set; }
    }
}
