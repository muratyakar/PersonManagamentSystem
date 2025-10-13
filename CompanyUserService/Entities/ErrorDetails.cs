namespace CompanyUserService.Entities
{
    public class ErrorDetails
    {
        public int Status { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? StackTrace { get; set; }
    }
}
