namespace LicenseDocumentService.Utils
{
    public static class LicenseDocumentValidator
    {
        public static bool IsValidDate(DateTime date)
        {
            return date <= DateTime.Now;
        }

        public static bool IsLicenseNumberValid(string? licenseNumber)
        {
            return !string.IsNullOrWhiteSpace(licenseNumber);
        }
    }
}
