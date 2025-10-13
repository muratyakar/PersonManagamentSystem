namespace DebitService.Utils
{
    public static class DateHelper
    {
        public static bool IsFutureDate(DateTime? date)
        {
            if (!date.HasValue) return false;
            return date.Value.Date > DateTime.Now.Date;
        }

        public static int CalculateDaysBetween(DateTime? start, DateTime? end)
        {
            if (!start.HasValue || !end.HasValue) return 0;
            return (end.Value.Date - start.Value.Date).Days;
        }

        public static bool IsValidDate(DateTime? date)
        {
            return date.HasValue && date.Value > DateTime.MinValue;
        }
    }
}
