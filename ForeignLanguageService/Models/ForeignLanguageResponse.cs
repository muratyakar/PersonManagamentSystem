namespace ForeignLanguageService.Models
{
    public class ForeignLanguageResponse
    {
        public int Id { get; set; }
        public int? Order { get; set; }
        public string? LanguageCode { get; set; }
        public string? LanguageName { get; set; }
        public string? Description { get; set; }
    }
}
