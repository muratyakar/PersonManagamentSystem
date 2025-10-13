namespace LogsService.Models
{
    public class LoginLogRequest
    {
        public int LoginId { get; set; }
        public DateTime ActionTime { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
