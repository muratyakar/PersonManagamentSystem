namespace ForeignLanguageService.Models
{
    public class ForeignLanguageRequest
    {
        public int? Order { get; set; }
        public string? LanguageCode { get; set; }
        public string? LanguageName { get; set; }
        public string? Description { get; set; }
    }
}
