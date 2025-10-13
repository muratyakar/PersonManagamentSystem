namespace FcmTokenService.Utils
{
    public static class ValidationHelper
    {
        public static bool IsDateInPast(DateTime? date)
        {
            if (date == null) return false;
            return date.Value.Date < DateTime.Now.Date;
        }

        public static bool IsValidFcmToken(string? token)
        {
            if(string.IsNullOrWhiteSpace(token)) return false;
            return token.Length >= 10 && token.Length <= 255;
        }

        public static bool IsValidInstallmentCount(int? count)
        {
            if (count == null) return true;
            return count >= 1 && count <= 12;
        }
    }
}
