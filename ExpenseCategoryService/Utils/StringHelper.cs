namespace ExpenseCategoryService.Utils
{
    public static class StringHelper
    {
        public static bool IsValidLength(string? value, int maxLength)
        {
            return !string.IsNullOrWhiteSpace(value) && value.Length <= maxLength;
        }

        public static string? TrimOrNull(string? value)
        {
            return string.IsNullOrWhiteSpace(value) ? null : value.Trim();
        }
    }
}
