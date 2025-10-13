using System.Diagnostics.CodeAnalysis;

namespace OvertimeService.Utils
{
    public class OvertimeCalculator
    {
        public static (double totalHours, int totalMinutes) CalculateDuration(DateTime start, DateTime end)
        {
            if (end <= start)
            {
                throw new ArgumentException("Bitiş saati başlangıç ​​saatinden sonra olmalıdır.");
            }

            var duration = end - start;

            double totalHours = Math.Floor(duration.TotalMinutes / 60.0 * 100) / 100.0;
            int totalMinutes = (int)duration.TotalMinutes;

            return (totalHours, totalMinutes);
        }
    }
}
