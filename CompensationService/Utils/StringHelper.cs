namespace CompensationService.Utils
{
    public static class StringHelper
    {
        public static string? TrimOrNull(string? input)
        {
            return string.IsNullOrWhiteSpace(input) ? null : input.Trim();
        }

        public static bool IsValidLength(string? input, int maxLength)
        {
            return input != null && input.Length <= maxLength;
        }
    }
}
