namespace WorkScheduleService.Entities
{
    public class WorkSchedule
    {
        public int Id { get; set; }
        public int? CompanyId { get; set; }
        public int? BranchId { get; set; }
        public int? DepartmentId { get; set; }


        public string? CalendarName { get; set; }
        public string? Description { get; set; }
        public int? Order { get; set; }

        public bool Day1 { get; set; }
        public bool Day2 { get; set; }
        public bool Day3 { get; set; }
        public bool Day4 { get; set; }
        public bool Day5 { get; set; }
        public bool Day6 { get; set; }
        public bool Day7 { get; set; }


        public string? Shift1Start { get; set; }
        public string? Shift2Start { get; set; }
        public string? Shift3Start { get; set; }
        public string? Shift4Start { get; set; }
        public string? Shift5Start { get; set; }
        public string? Shift6Start { get; set; }
        public string? Shift7Start { get; set; }

        public string? Shift1End { get; set; }
        public string? Shift2End { get; set; }
        public string? Shift3End { get; set; }
        public string? Shift4End { get; set; }
        public string? Shift5End { get; set; }
        public string? Shift6End { get; set; }
        public string? Shift7End { get; set; }

        public string? Break001 { get; set; }
        public string? Break002 { get; set; }
        public string? Break003 { get; set; }
        public string? Break004 { get; set; }
        public string? Break005 { get; set; }
        public string? Break006 { get; set; }
        public string? Break007 { get; set; }

        public string? LunchBreak1 { get; set; }
        public string? LunchBreak2 { get; set; }
        public string? LunchBreak3 { get; set; }
        public string? LunchBreak4 { get; set; }
        public string? LunchBreak5 { get; set; }
        public string? LunchBreak6 { get; set; }
        public string? LunchBreak7 { get; set; }


        public string? LunchBreak1End { get; set; }
        public string? LunchBreak2End { get; set; }
        public string? LunchBreak3End { get; set; }
        public string? LunchBreak4End { get; set; }
        public string? LunchBreak5End { get; set; }
        public string? LunchBreak6End { get; set; }
        public string? LunchBreak7End { get; set; }

        public bool Locked { get; set; }
        public bool Deleted { get; set; }

        public int? CreatedBy { get; set; }
        public int? UpdatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

    }
}
