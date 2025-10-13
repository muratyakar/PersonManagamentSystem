namespace WorkScheduleService.Models
{
    public class WorkScheduleResponse : WorkScheduleRequest
    {
        public int Id { get; set; }
        public bool Locked { get; set; }
        public bool Deleted { get; set; }

        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
