namespace SearchService.Models
{
    public class PersonSearchRequest
    {
        public string? Query { get; set; }
        public string? TCKNO { get; set; }
        public string? SicilNo { get; set; }
        public string? Eposta { get; set; }
        public string? Cinsiyet { get; set; }
        public string? Uyrugu { get; set; }
        public string? MedeniDurumu { get; set; }
        public string? CalismaTipi { get; set; }
        public string? SozlesmeTipi { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? DataSource { get; set; } // "sql", "mongo", "all"
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SortBy { get; set; } = "KayitTarihi";
        public string? SortOrder { get; set; } = "desc"; // "asc" veya "desc"
    }
}
