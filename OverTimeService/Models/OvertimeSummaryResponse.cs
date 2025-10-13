namespace OvertimeService.Models
{
    public class OvertimeSummaryResponse
    {
        public int PersonelId { get; set; }
        public int TotalOvertimeCount { get; set; }
        public double TotalHours { get; set; }
        public int TotalMinutes { get; set; }
        public DateTime? LastOvertimeDate { get; set; }
    }
}
