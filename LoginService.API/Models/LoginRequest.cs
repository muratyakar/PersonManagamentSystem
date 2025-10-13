namespace LoginService.Models
{
    public class LoginRequest
    {
        public string? Code { get; set; }
        public int? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public string? Username { get; set; }
        public string? Domain { get; set; }
        public DateTime? LoginTime { get; set; }
        public string? Data { get; set; }
        public string? Verification { get; set; }
    }
}
