namespace SmsApprovalService.Utils
{
    public static class ValidationHelper
    {
        public static bool IsValidPhoneNumber(string phoneNumber)
        {
            return !string.IsNullOrEmpty(phoneNumber) && phoneNumber.StartsWith("+90") && phoneNumber.Length == 13;
        }

        public static bool IsValidApprovalCode(string code)
        {
            return !string.IsNullOrEmpty(code) && code.Length == 6 && code.All(char.IsDigit);
        }
    }
}
