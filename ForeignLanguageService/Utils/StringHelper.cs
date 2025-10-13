namespace ForeignLanguageService.Utils
{
    public static class StringHelper
    {
        public static string? TrimOrNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
