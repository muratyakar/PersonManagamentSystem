namespace LeaveService.Entities
{
    public class LeaveTypeDetail
    {
        public LeaveTypeEnum LeaveType { get; set; }
        public string Description { get; set; } = string.Empty;
        public int DefaultDays { get; set; }
        public DateTime IzinBasZamani { get; set; }
        public DateTime IzinBitZamani { get; set; }
        public string? Gender { get; set; }
        public int? MinAge { get; set; }
        public int? MaxAge { get; set; }
    }
}
