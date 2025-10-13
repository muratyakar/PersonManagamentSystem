namespace WorkScheduleService.Utils
{
    public static class DateHelper
    {
        public static bool IsValidDate(DateTime? date)
        {
            return date.HasValue && date.Value != default;
        }

        public static int CalculateAge(DateTime birthDate)
        {
            var today = DateTime.Today;
            var age = today.Year - birthDate.Year;
            if (birthDate.Date > today.AddYears(-age)) age--;
            return age;
        }
    }
}
