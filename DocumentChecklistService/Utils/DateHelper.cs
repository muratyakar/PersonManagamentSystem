namespace DocumentControlListService.Utils
{
    public static class DateHelper
    {
        public static bool IsValidDate(DateTime? date)
        {
            return date.HasValue && date.Value != default;
        }
    }
}
