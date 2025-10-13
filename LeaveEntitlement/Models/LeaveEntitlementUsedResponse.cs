namespace LeaveEntitlementService.Models
{
    public class LeaveEntitlementUsedResponse
    {
        public int PersonelId { get; set; }
        public int TotalGun { get; set; }
        public int TotalSaat { get; set; }
        public int TotalDakika { get; set; }
        public int EntitlementCount { get; set; }
    }
}
