namespace LogsService.Models
{
    public class LoginLogResponse
    {
        public int Id { get; set; }
        public int LoginId { get; set; }
        public DateTime ActionTime { get; set; }
        public string Url { get; set; } = string.Empty;
    }
}
