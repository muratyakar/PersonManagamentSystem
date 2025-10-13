namespace SearchService.Models
{
    public class LeaveSearchRequest
    {
        public string? Query { get; set; }
        public int? PersonelId { get; set; }
        public int? IzinTipi { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? DataSource { get; set; } // "sql", "mongo", "all"
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; } = "IzinBasZamani";
        public string? SortOrder { get; set; } = "desc"; // "asc" veya "desc"
    }
}
