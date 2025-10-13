namespace AllowanceService.Utils
{
    public static class DateHelper
    {
        public static int CalculateDaysBetween(DateTime start, DateTime end)
        {
            return (end - start).Days;
        }

        public static bool IsFutureDate(DateTime date)
        {
            return date > DateTime.Now;
        }

        public static bool IsValidRange(DateTime start, DateTime end)
        {
            return start <= end;
        }
    }
}
