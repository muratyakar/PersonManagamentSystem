namespace LoginService.Entities
{
    public class Login
    {
        public int Id { get; set; }
        public Guid Code { get; set; }
        public int? UserId { get; set; }
        public string? FullName { get; set; }
        public string? Role { get; set; }
        public string? Username { get; set; }
        public string? Domain { get; set; }
        public DateTime? LoginTime { get; set; }
        public DateTime? LastActivityTime { get; set; }
        public DateTime? LogoutTime { get; set; }
        public string? Data { get; set; }
        public string? Verification { get; set; }
    }
}
