namespace SmsDetailService.Utils
{
    public static class ValidationHelper
    {
        public static bool IsValidPhoneNumber(string? phoneNumber)
        {
            if (string.IsNullOrWhiteSpace(phoneNumber))
                return false;

            return System.Text.RegularExpressions.Regex.IsMatch(phoneNumber, @"^\+?[0-9]{10,15}$");
        }

        public static bool IsValidDate(DateTime? date)
        {
            return date.HasValue && date.Value > new DateTime(2000, 1, 1);
        }
    }
}
