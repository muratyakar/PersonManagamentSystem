namespace ExpenseCategoryService.Utils
{
    public static class DateHelper
    {
        public static bool IsValidDate(DateTime? date)
        {
            return date.HasValue && date.Value != default;
        }

        public static string FormatDate(DateTime? date)
        {
            return date?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty;
        }
    }
}
