namespace DocumentApprovalService.Utils
{
    public static class ValidationHelper
    {
        public static bool IsValidDate(DateTime? date)
        {
            return date != null && date > DateTime.MinValue;
        }

        public static bool IsNotEmpty(string? input)
        {
            return !string.IsNullOrWhiteSpace(input);
        }
    }
}
